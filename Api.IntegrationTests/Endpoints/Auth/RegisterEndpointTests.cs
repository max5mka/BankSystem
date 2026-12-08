using Api.IntegrationTests.TestData;
using Contracts.Auth;
using Domain.Exceptions.Account;
using Org.BouncyCastle.Asn1.Esf;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Endpoints.Auth
{
    public class RegisterEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task Register_ReturnsOkResult()
        {
            // Arrange
            var request = new RegisterRequest("login", "password1");

            // Act
            var response = await Client.PostAsJsonAsync("/api/register", request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Register_ReturnsConflictResult_WhenAccountAlreadyExists()
        {
            // Arrange
            var existingAccount = AccountsData.GetRandomAccount();
            await Factory.SeedEntity(existingAccount);

            var request = new RegisterRequest(existingAccount.Login, "otherPassword");
            var expectedMessage = new AccountAlreadyExistsException(existingAccount.Login).Message;

            // Act
            var response = await Client.PostAsJsonAsync("/api/register", request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Contains(expectedMessage, await response.Content.ReadAsStringAsync());
        }
    }
}