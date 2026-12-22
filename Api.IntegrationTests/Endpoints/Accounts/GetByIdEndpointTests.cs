using Abstractions;
using Api.IntegrationTests.TestData;
using Application.UseCases.Accounts;
using Domain.Entities.Accounts;
using Domain.Exceptions.Account;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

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

        [Fact]
        public async Task GetById_ReturnsInternalServerError_WhenCiphertextIsCorrupted()
        {
            // Arrange
            var account = AccountsData.GetRandomAccount();

            await Factory.SeedAccountAsync(account);

            using var authClient = await GetAuthorizedClientAsync(account.Id);

            await using var scope = Factory.Services.CreateAsyncScope();

            var context = scope.ServiceProvider
                .GetRequiredService<DataContext>();

            var ciphertext = await context.Accounts
                .Where(a => a.Id == account.Id)
                .Select(a => a.PhoneNumberCiphertext)
                .SingleAsync();

            var expectedMessage = "Something went wrong";

            ciphertext[0] ^= 1;

            await context.Accounts
                .Where(a => a.Id == account.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.PhoneNumberCiphertext, ciphertext));

            // Act
            using var response = await authClient.GetAsync(
                $"/api/accounts/{account.Id}");

            // Assert
            Assert.Equal(
                HttpStatusCode.InternalServerError,
                response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(body);
            var error = document.RootElement
                .GetProperty("error")
                .GetString();

            Assert.Equal(expectedMessage, error);
            Assert.DoesNotContain(account.PhoneNumber.Value, body);
        }
    }
}
