namespace Application.Abstractions
{
    public interface IJwtOptions
    {
        TimeSpan RefreshTokenLifetime { get; }
    }
}
