using Abstractions;
using Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Security.Options;

namespace Security
{
    public static class ConfigureService
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services, IConfiguration config)
        {
            /*** PhoneNumber ***/
            services.AddSingleton<
                IValidateOptions<PhoneNumberProtectionOptions>,
                PhoneNumberProtectionOptionsValidator>();

            services.AddOptions<PhoneNumberProtectionOptions>()
                .Bind(config.GetSection(PhoneNumberProtectionOptions.SectionName))
                .ValidateOnStart();

            services.AddSingleton<IPhoneNumberHasher, PhoneNumberHasher>();
            services.AddSingleton<IPhoneNumberEncryptionService, PhoneNumberEncryptionService>();

            /*** Jwt ***/
            services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();

            services.AddOptions<JwtOptions>()
                .Bind(config.GetSection(JwtOptions.SectionName))
                .ValidateOnStart();

            services.AddScoped<IJwtOptions>(sp =>
                sp.GetRequiredService<IOptions<JwtOptions>>().Value);

            services.AddSingleton<IJwtService, JwtService>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();

            services.AddSingleton<IBankAccountNumberGenerator, BankAccountNumberGenerator>();

            return services;
        }
    }
}
