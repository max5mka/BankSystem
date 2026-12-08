using Domain.Abstractions.Repositories;
using Domain.Entities.RefreshTokens;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    internal class RefreshTokenRepository(DataContext context) : IRefreshTokenRepository
    {
        public async Task<RefreshToken> AddAsync(RefreshToken refreshToken, CancellationToken ct)
        {
            await context
                .RefreshTokens
                .AddAsync(refreshToken, ct);
            return refreshToken;
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
        {
            return await context
                .RefreshTokens
                .AsNoTracking()
                .Include(rt => rt.Account)
                .FirstOrDefaultAsync(x => x.Token == token, ct);
        }

        public async Task DeleteAllByAccountIdAsync(Guid accountId, CancellationToken ct)
        {
            await context
                .RefreshTokens
                .Where(rt => rt.AccountId == accountId)
                .ExecuteDeleteAsync(ct);
        }
    }
}
