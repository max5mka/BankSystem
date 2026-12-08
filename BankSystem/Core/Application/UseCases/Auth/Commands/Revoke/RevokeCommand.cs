using MediatR;

namespace Application.UseCases.Auth.Commands.Revoke
{
    public sealed record RevokeCommand(Guid AccountId) : IRequest;
}
