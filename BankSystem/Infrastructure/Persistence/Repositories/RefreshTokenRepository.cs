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
                .FirstOrDefaultAsync(x => x.Token == token, ct);
        }

        public async Task DeleteAllByUserIdAsync(Guid userId, CancellationToken ct)
        {
            await context
                .RefreshTokens
                .Where(rt => rt.UserId == userId)
                .ExecuteDeleteAsync(ct);
        }
    }
}
