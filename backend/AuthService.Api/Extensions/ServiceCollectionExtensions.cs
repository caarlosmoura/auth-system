using System.Text;
using AuthService.Infrastructure;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace AuthService.Api.Extensions;

public static class ServiceCollectionExtensions
{
    private const string FrontendCorsPolicy = "FrontendCorsPolicy";

    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddControllers();
        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicy, policy =>
            {
                policy
                    .WithOrigins("http://localhost:5173", "https://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Auth Service API",
                Version = "v1",
                Description = "Microservico de autenticacao com JWT e refresh tokens persistidos."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Informe o access token no formato Bearer {token}."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = signingKey,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        return services;
    }

    public static WebApplication UseApiServices(this WebApplication app)
    {
        app.UseCors(FrontendCorsPolicy);
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        var migrationsAssembly = dbContext.GetService<IMigrationsAssembly>();

        if (migrationsAssembly.Migrations.Any())
        {
            await dbContext.Database.MigrateAsync();
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync();
        }

        await dbContext.Database.ExecuteSqlRawAsync(
            """
            IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Users] (
                    [Id] uniqueidentifier NOT NULL,
                    [Email] nvarchar(255) NOT NULL,
                    [PasswordHash] nvarchar(512) NOT NULL,
                    [CreatedAtUtc] datetimeoffset NOT NULL,
                    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
                );

                CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);
            END;

            IF OBJECT_ID(N'[dbo].[RefreshSessions]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[RefreshSessions] (
                    [Id] uniqueidentifier NOT NULL,
                    [UserId] uniqueidentifier NOT NULL,
                    [RefreshTokenHash] nvarchar(128) NOT NULL,
                    [ExpiresAtUtc] datetimeoffset NOT NULL,
                    [CreatedAtUtc] datetimeoffset NOT NULL,
                    [RevokedAtUtc] datetimeoffset NULL,
                    CONSTRAINT [PK_RefreshSessions] PRIMARY KEY ([Id]),
                    CONSTRAINT [FK_RefreshSessions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]) ON DELETE CASCADE
                );

                CREATE UNIQUE INDEX [IX_RefreshSessions_RefreshTokenHash] ON [dbo].[RefreshSessions] ([RefreshTokenHash]);
                CREATE INDEX [IX_RefreshSessions_UserId] ON [dbo].[RefreshSessions] ([UserId]);
            END;
            """);
    }
}
