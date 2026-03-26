using AuthService.Domain.Entities;

namespace AuthService.Domain.Repositories;

public interface IRefreshSessionRepository
{
    Task AddAsync(RefreshSession session, CancellationToken cancellationToken);
    Task<RefreshSession?> GetByTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
