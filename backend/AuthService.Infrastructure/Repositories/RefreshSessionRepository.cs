using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

public sealed class RefreshSessionRepository(AuthDbContext dbContext) : IRefreshSessionRepository
{
    public async Task AddAsync(RefreshSession session, CancellationToken cancellationToken)
    {
        await dbContext.RefreshSessions.AddAsync(session, cancellationToken);
    }

    public Task<RefreshSession?> GetByTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken)
    {
        return dbContext.RefreshSessions.SingleOrDefaultAsync(
            x => x.RefreshTokenHash == refreshTokenHash,
            cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
