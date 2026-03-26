using AuthService.Application.DTOs;

namespace AuthService.Application.Contracts;

public interface IAuthService
{
    Task<UserProfileDto> RegisterAsync(string email, string password, CancellationToken cancellationToken);
    Task<AuthResultDto> LoginAsync(string email, string password, CancellationToken cancellationToken);
    Task<AuthResultDto> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken);
    Task<UserProfileDto?> GetMeAsync(Guid userId, CancellationToken cancellationToken);
}
