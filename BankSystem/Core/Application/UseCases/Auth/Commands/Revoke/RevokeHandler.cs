using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using MediatR;

namespace Application.UseCases.Auth.Commands.Revoke
{
    public class RevokeHandler(
        IUnitOfWork unitOfWork,
        IRefreshTokenRepository refreshTokenRepository
    ) : IRequestHandler<RevokeCommand>
    {
        public async Task Handle(RevokeCommand request, CancellationToken ct)
        {
            await refreshTokenRepository.DeleteAllByAccountIdAsync(request.AccountId, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
