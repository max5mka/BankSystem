using MediatR;

namespace Application.UseCases.Auth.Commands.Register
{
    public sealed record RegisterCommand(string Login, string Password) : IRequest;
}
