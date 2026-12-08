using MediatR;

namespace Application.UseCases.Auth.Commands.LogIn
{
    public sealed record LogInCommand(string Login, string Password) : IRequest<AuthResponse>;
}
