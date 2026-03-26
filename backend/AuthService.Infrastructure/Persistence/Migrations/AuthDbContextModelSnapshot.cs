using System;
using AuthService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AuthService.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AuthDbContext))]
partial class AuthDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "8.0.24");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 128);

        modelBuilder.Entity("AuthService.Domain.Entities.RefreshSession", b =>
        {
            b.Property<Guid>("Id").HasColumnType("uniqueidentifier");
            b.Property<DateTimeOffset>("CreatedAtUtc").HasColumnType("datetimeoffset");
            b.Property<DateTimeOffset>("ExpiresAtUtc").HasColumnType("datetimeoffset");
            b.Property<string>("RefreshTokenHash").IsRequired().HasMaxLength(128).HasColumnType("nvarchar(128)");
            b.Property<DateTimeOffset?>("RevokedAtUtc").HasColumnType("datetimeoffset");
            b.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            b.HasKey("Id");
            b.HasIndex("RefreshTokenHash").IsUnique();
            b.HasIndex("UserId");
            b.ToTable("RefreshSessions");
        });

        modelBuilder.Entity("AuthService.Domain.Entities.User", b =>
        {
            b.Property<Guid>("Id").HasColumnType("uniqueidentifier");
            b.Property<DateTimeOffset>("CreatedAtUtc").HasColumnType("datetimeoffset");
            b.Property<string>("PasswordHash").IsRequired().HasMaxLength(512).HasColumnType("nvarchar(512)");
            b.HasKey("Id");
            b.ToTable("Users");
        });

        modelBuilder.Entity("AuthService.Domain.Entities.User", b =>
        {
            b.OwnsOne("AuthService.Domain.ValueObjects.Email", "Email", b1 =>
            {
                b1.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
                b1.Property<string>("Value").IsRequired().HasMaxLength(255).HasColumnType("nvarchar(255)").HasColumnName("Email");
                b1.HasKey("UserId");
                b1.HasIndex("Value").IsUnique();
                b1.ToTable("Users");
                b1.WithOwner().HasForeignKey("UserId");
            });

            b.Navigation("Email").IsRequired();
        });

        modelBuilder.Entity("AuthService.Domain.Entities.RefreshSession", b =>
        {
            b.HasOne("AuthService.Domain.Entities.User", "User")
                .WithMany("Sessions")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("User");
        });
#pragma warning restore 612, 618
    }
}
