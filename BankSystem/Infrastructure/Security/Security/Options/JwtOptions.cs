using Application.Abstractions;

namespace Security.Options
{
    public class JwtOptions : IJwtOptions
    {
        public const string SectionName = "Jwt";
        public required string SecretKey { get; set; }
        public required TimeSpan AccessTokenExpires { get; set; }
        public required TimeSpan RefreshTokenExpires { get; set; }
        public TimeSpan RefreshTokenLifetime => RefreshTokenExpires;
    }
}
