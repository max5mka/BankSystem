using Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Security
{
    public static class ConfigureService
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services, IConfiguration config)
        {
            var configSection = config.GetSection(JwtSettings.SectionName);
            services.Configure<JwtSettings>(configSection);
            services.AddScoped<IJwtSettings>(sp =>
                sp.GetRequiredService<IOptions<JwtSettings>>().Value);

            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            return services;
        }
    }
}
