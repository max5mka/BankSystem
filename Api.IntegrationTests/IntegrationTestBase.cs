using Application.Abstractions;
using Domain.Entities.Accounts;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Api.IntegrationTests
{
    [Collection(nameof(IntegrationTestCollection))]
    public class IntegrationTestBase(ApplicationFactory factory) : IAsyncLifetime
    {
        protected readonly HttpClient Client = factory.CreateClient();
        protected readonly ApplicationFactory Factory = factory;

        public async Task InitializeAsync()
        {
            await Factory.ResetDatabaseAsync();
            // await Factory.ResetCacheAsync();
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        protected async Task<HttpClient> GetAuthorizedClientAsync(Guid accountId)
        {
            using var scope = Factory.Services.CreateScope();
            var tokenGenerator = scope.ServiceProvider.GetRequiredService<IJwtService>();
            var token = tokenGenerator.GenerateAccessToken(accountId);

            var client = Factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return client;
        }
    }
}
