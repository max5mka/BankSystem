using Domain.Exceptions.Common;

namespace Domain.Exceptions.Auth
{
    public sealed class InvalidCredentialsException() : UnauthorizedException("Incorrect phone number or password.");
}
