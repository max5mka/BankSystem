namespace Application.Abstractions
{
    public interface IJwtService
    {
        string GenerateAccessToken(Guid accountId);

        string GenerateRefreshToken();
    }
}
