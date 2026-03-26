namespace AuthService.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "AuthService";
    public string Audience { get; init; } = "AuthClient";
    public string SigningKey { get; init; } = "change-this-super-secret-key-for-dev-only";
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;
}
