using AuthService.Domain.Common;
using AuthService.Domain.ValueObjects;

namespace AuthService.Domain.Entities;

public sealed class User : Entity
{
    private readonly List<RefreshSession> _sessions = [];

    private User()
    {
    }

    private User(Guid id, Email email, string passwordHash, DateTimeOffset createdAtUtc)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAtUtc = createdAtUtc;
    }

    public Email Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<RefreshSession> Sessions => _sessions.AsReadOnly();

    public static User Register(Email email, string passwordHash, DateTimeOffset createdAtUtc)
    {
        return new User(Guid.NewGuid(), email, passwordHash, createdAtUtc);
    }

    public RefreshSession OpenSession(
        string refreshTokenHash,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset createdAtUtc)
    {
        var session = RefreshSession.Create(Id, refreshTokenHash, expiresAtUtc, createdAtUtc);
        _sessions.Add(session);
        return session;
    }
}
