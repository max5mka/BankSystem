namespace Application.Abstractions
{
    public interface IJwtSettings
    {
        TimeSpan RefreshTokenLifetime { get; }
    }
}
