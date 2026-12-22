using Application.Abstractions;
using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Exceptions.Auth;
using MediatR;

namespace Application.UseCases.Auth.Commands.Refresh
{
    public class RefreshHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        IJwtOptions jwtSettings,
        IRefreshTokenRepository refreshTokenRepository
    ) : IRequestHandler<RefreshCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(RefreshCommand request, CancellationToken ct)
        {
            var refreshToken = await refreshTokenRepository.GetByTokenAsync(request.refreshToken, ct);

            if (refreshToken is null || refreshToken.ExpiresOnUtc < DateTimeOffset.UtcNow)
                throw new InvalidRefreshTokenException();

            string accessToken = jwtService.GenerateAccessToken(refreshToken.AccountId);

            refreshToken.UpdateToken(
                jwtService.GenerateRefreshToken(),
                DateTimeOffset.UtcNow.Add(jwtSettings.RefreshTokenLifetime)
            );

            await unitOfWork.SaveChangesAsync(ct);

            return new AuthResponse(accessToken, refreshToken.Token);
        }
    }
}
