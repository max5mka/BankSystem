using Domain.Exceptions.Common;

namespace Domain.Exceptions.Auth
{
    public class InvalidRefreshTokenException() 
        : UnauthorizedException("Invalid or expired refresh token. Please log in again.");
}
