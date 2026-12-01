using Api.Utils;

namespace Api
{
    public static class ConfigureService
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddOpenApi();

            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            return services;
        }
    }
}
