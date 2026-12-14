using Api.IntegrationTests.TestData;
using Contracts.Auth;
using Domain.Exceptions.Account;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.IntegrationTests.Endpoints.Auth
{
    public class RegisterEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Theory]
        [InlineData("", "Phone number is required.")]
        [InlineData("111111111111", "Invalid phone number format.")]
        [InlineData("+1111111111", "Invalid phone number format.")]
        [InlineData("+111111111111", "Invalid phone number format.")]
        [InlineData("+1111111111a", "Invalid phone number format.")]
        public async Task Register_ReturnsBadRequest_WhenPhoneNumberIsInvalid(
            string phoneNumber, string expectedMessage)
        {
            // Arrange
            var request = new RegisterRequest(phoneNumber, "password1");

            // Act
            using var response = await Client.PostAsJsonAsync("/api/register", request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            var error = Assert.Single(body.GetProperty("errors").EnumerateArray());

            Assert.Equal(nameof(request.PhoneNumber), error.GetProperty("field").GetString());
            Assert.Equal(expectedMessage, error.GetProperty("message").GetString());
        }

        [Fact]
        public async Task Register_ReturnsOkResult()
        {
            // Arrange
            var request = new RegisterRequest("+11111111111", "password1");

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

            var request = new RegisterRequest(existingAccount.PhoneNumber.Value, "otherPassword");
            var expectedMessage = new AccountAlreadyExistsException().Message;

            // Act
            var response = await Client.PostAsJsonAsync("/api/register", request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Contains(expectedMessage, await response.Content.ReadAsStringAsync());
        }
    }
}
