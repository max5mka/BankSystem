using Domain.Entities.Accounts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using Persistence.Mappers;
using Respawn;
using System.Security.Cryptography;
using Testcontainers.MsSql;
using Testcontainers.Redis;

namespace Api.IntegrationTests
{
    public class ApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly MsSqlContainer _dbContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("Admin123!")
            .Build();

        private readonly RedisContainer _redisConntainer = new RedisBuilder("redis:8.12.0")
            .Build();

        private SqlConnection _dbConnection = null!;
        private Respawner _respawner = null!;

        public async Task InitializeAsync()
        {
            await Task.WhenAll(
                _dbContainer.StartAsync(),
                _redisConntainer.StartAsync()
            );

            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();
            await db.Database.MigrateAsync();

            _dbConnection = new SqlConnection(_dbContainer.GetConnectionString());
            await _dbConnection.OpenAsync();

            _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
            {
                DbAdapter = DbAdapter.SqlServer,
                TablesToIgnore = ["__EFMigrationsHistory"]
            });
        }

        public new async Task DisposeAsync()
        {
            await _dbConnection.CloseAsync();
            await _dbContainer.DisposeAsync();
            await _redisConntainer.DisposeAsync();
            await base.DisposeAsync();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration((_, cfg) =>
                cfg.AddInMemoryCollection([
                    new KeyValuePair<string, string?>(
                        "ConnectionStrings:MSSQL",
                        _dbContainer.GetConnectionString()),

                    new KeyValuePair<string, string?>(
                        "PhoneNumberProtection:EncryptionKey",
                        GenerateKey()),

                    new KeyValuePair<string, string?>(
                        "PhoneNumberProtection:HashingKey",
                        GenerateKey())

                    // TODO redis connection string
                    ])
            );

            // TODO add Redis configuration
        }

        public async Task ResetDatabaseAsync()
        {
            await _respawner.ResetAsync(_dbConnection);
        }

        // TODO ResetRedisAsync
        /*public async Task ResetCacheAsync()
        {
            throw new NotImplementedException();
        }*/

        public async Task<TEntity[]> SeedEntity<TEntity>(params TEntity[] entities) where TEntity : class
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();

            await db.Set<TEntity>().AddRangeAsync(entities);
            await db.SaveChangesAsync();

            return entities;
        }

        public async Task SeedAccountAsync(Account account)
        {
            using var scope = Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<DataContext>();

            var mapper = scope.ServiceProvider
                .GetRequiredService<AccountMapper>();

            var entity = mapper.ToEntity(account);

            await db.Accounts.AddAsync(entity);
            await db.SaveChangesAsync();
        }

        private static string GenerateKey()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }
    }
}
