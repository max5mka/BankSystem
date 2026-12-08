using Domain.Exceptions.Common;

namespace Domain.Exceptions.Auth
{
    public sealed class InvalidCredentialsException() : UnauthorizedException("Incorrect login or password.");
}
