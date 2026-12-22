using Api.IntegrationTests.TestData;
using Application.UseCases.Accounts;
using Domain.Entities.Accounts;
using Domain.Exceptions.Account;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Endpoints.Accounts
{
    public class GetByIdEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Theory]
        [ClassData(typeof(AccountsData))]
        public async Task GetById_ReturnsOkResultAndResponse(Account account)
        {
            // Arrange
            await Factory.SeedAccountAsync(account);
            var authClient = await GetAuthorizedClientAsync(account.Id);

            // Act
            var response = await authClient.GetAsync($"/api/accounts/{account.Id}");

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<AccountResponse>();
            Assert.NotNull(result);

            Assert.Equal(account.Id, result.AccountId);
            Assert.Equal(account.PhoneNumber.Value, result.PhoneNumber);
        }

        [Theory]
        [ClassData(typeof(InvalidIds))]
        public async Task GetById_ReturnsNotFoundResult_WhenAccountDoesNotExist(Guid invalidAccountId)
        {
            // Arrange
            var account = AccountsData.GetRandomAccount();
            await Factory.SeedAccountAsync(account);
            var authClient = await GetAuthorizedClientAsync(account.Id);

            var expectedMessage = new AccountNotFoundException(invalidAccountId).Message;

            // Act
            var response = await authClient.GetAsync($"/api/accounts/{invalidAccountId}");

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();
            Assert.Contains(expectedMessage, result);
        }
    }
}
