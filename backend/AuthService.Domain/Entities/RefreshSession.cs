using AuthService.Domain.Common;

namespace AuthService.Domain.Entities;

public sealed class RefreshSession : Entity
{
    private RefreshSession()
    {
    }

    private RefreshSession(
        Guid id,
        Guid userId,
        string refreshTokenHash,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        UserId = userId;
        RefreshTokenHash = refreshTokenHash;
        ExpiresAtUtc = expiresAtUtc;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid UserId { get; private set; }
    public string RefreshTokenHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? RevokedAtUtc { get; private set; }
    public User User { get; private set; } = null!;

    public bool IsActive(DateTimeOffset nowUtc)
    {
        return RevokedAtUtc is null && ExpiresAtUtc > nowUtc;
    }

    public void Revoke(DateTimeOffset revokedAtUtc)
    {
        RevokedAtUtc ??= revokedAtUtc;
    }

    public static RefreshSession Create(
        Guid userId,
        string refreshTokenHash,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset createdAtUtc)
    {
        return new RefreshSession(Guid.NewGuid(), userId, refreshTokenHash, expiresAtUtc, createdAtUtc);
    }
}
