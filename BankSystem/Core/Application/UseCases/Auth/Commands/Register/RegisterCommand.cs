using MediatR;

namespace Application.UseCases.Auth.Commands.Register
{
    public sealed record RegisterCommand(string PhoneNumber, string Password) : IRequest;
}
