using Domain.Entities.RefreshTokens;

namespace Domain.Abstractions.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> AddAsync(RefreshToken refreshToken, CancellationToken ct);

        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct);

        Task DeleteAllByUserIdAsync(Guid userId, CancellationToken ct);
    }
}
