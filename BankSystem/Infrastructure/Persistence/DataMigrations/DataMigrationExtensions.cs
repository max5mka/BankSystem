using Microsoft.Extensions.DependencyInjection;

namespace Persistence.DataMigrations
{
    public static class DataMigrationExtensions
    {
        public static async Task MigratePhoneNumbersAsync(
            this IServiceProvider services,
            CancellationToken ct = default)
        {
            await using var scope = services.CreateAsyncScope();

            var migration = scope.ServiceProvider
                .GetRequiredService<PhoneNumberDataMigration>();

            await migration.ExecuteAsync(ct);
        }
    }
}
