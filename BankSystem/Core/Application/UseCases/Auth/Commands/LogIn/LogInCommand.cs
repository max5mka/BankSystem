using MediatR;

namespace Application.UseCases.Auth.Commands.LogIn
{
    public sealed record LogInCommand(string PhoneNumber, string Password) : IRequest<AuthResponse>;
}
