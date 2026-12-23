namespace Application.Abstractions
{
    public interface IJwtService
    {
        string GenerateAccessToken(Guid userId);

        string GenerateRefreshToken();
    }
}
