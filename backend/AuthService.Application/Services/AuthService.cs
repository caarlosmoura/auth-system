using AuthService.Application.Contracts;
using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Domain.ValueObjects;

namespace AuthService.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IRefreshSessionRepository refreshSessionRepository,
    IPasswordHasher passwordHasher,
    ITokenFactory tokenFactory,
    IDateTimeProvider dateTimeProvider) : IAuthService
{
    private const int MinimumPasswordLength = 8;

    public async Task<UserProfileDto> RegisterAsync(string email, string password, CancellationToken cancellationToken)
    {
        ValidatePassword(password);

        var normalizedEmail = Email.Create(email);
        var existingUser = await userRepository.GetByEmailAsync(normalizedEmail.Value, cancellationToken);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var passwordHash = passwordHasher.Hash(password);
        var user = User.Register(normalizedEmail, passwordHash, dateTimeProvider.UtcNow);

        await userRepository.AddAsync(user, cancellationToken);
        await refreshSessionRepository.SaveChangesAsync(cancellationToken);

        return new UserProfileDto(user.Id, user.Email.Value);
    }

    public async Task<AuthResultDto> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        var normalizedEmail = Email.Create(email);
        var user = await userRepository.GetByEmailAsync(normalizedEmail.Value, cancellationToken);

        if (user is null || !passwordHasher.Verify(password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var tokens = tokenFactory.Create(user, dateTimeProvider.UtcNow);
        var refreshSession = user.OpenSession(
            tokenFactory.HashRefreshToken(tokens.RefreshToken),
            tokens.RefreshTokenExpiresAtUtc,
            dateTimeProvider.UtcNow);

        await refreshSessionRepository.AddAsync(refreshSession, cancellationToken);
        await refreshSessionRepository.SaveChangesAsync(cancellationToken);

        return new AuthResultDto(user.Id, user.Email.Value, tokens);
    }

    public async Task<AuthResultDto> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new UnauthorizedAccessException("Refresh token is required.");
        }

        var refreshTokenHash = tokenFactory.HashRefreshToken(refreshToken);
        var session = await refreshSessionRepository.GetByTokenHashAsync(refreshTokenHash, cancellationToken);

        if (session is null || !session.IsActive(dateTimeProvider.UtcNow))
        {
            throw new UnauthorizedAccessException("Refresh token is invalid or expired.");
        }

        var user = await userRepository.GetByIdAsync(session.UserId, cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedAccessException("User not found.");
        }

        session.Revoke(dateTimeProvider.UtcNow);

        var tokens = tokenFactory.Create(user, dateTimeProvider.UtcNow);
        var replacementSession = user.OpenSession(
            tokenFactory.HashRefreshToken(tokens.RefreshToken),
            tokens.RefreshTokenExpiresAtUtc,
            dateTimeProvider.UtcNow);

        await refreshSessionRepository.AddAsync(replacementSession, cancellationToken);
        await refreshSessionRepository.SaveChangesAsync(cancellationToken);

        return new AuthResultDto(user.Id, user.Email.Value, tokens);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new UnauthorizedAccessException("Refresh token is required.");
        }

        var refreshTokenHash = tokenFactory.HashRefreshToken(refreshToken);
        var session = await refreshSessionRepository.GetByTokenHashAsync(refreshTokenHash, cancellationToken);

        if (session is null)
        {
            return;
        }

        session.Revoke(dateTimeProvider.UtcNow);
        await refreshSessionRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserProfileDto?> GetMeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : new UserProfileDto(user.Id, user.Email.Value);
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinimumPasswordLength)
        {
            throw new ArgumentException("Password must contain at least 8 characters.", nameof(password));
        }
    }
}
