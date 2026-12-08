using Domain.Entities.Accounts;

namespace Application.Abstractions
{
    public interface IJwtService
    {
        string GenerateAccessToken(Account account);

        string GenerateRefreshToken();
    }
}
