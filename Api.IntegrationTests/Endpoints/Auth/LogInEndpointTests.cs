using Contracts.Auth;
using Domain.Exceptions.Auth;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.IntegrationTests.Endpoints.Auth
{
    public class LogInEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Theory]
        [InlineData("", "Phone number is required.")]
        [InlineData("111111111111", "Invalid phone number format.")]
        [InlineData("+1111111111", "Invalid phone number format.")]
        [InlineData("+111111111111", "Invalid phone number format.")]
        [InlineData("+1111111111a", "Invalid phone number format.")]
        public async Task LogIn_ReturnsBadRequest_WhenPhoneNumberIsInvalid(
            string phoneNumber, string expectedMessage)
        {
            // Arrange
            var request = new LogInRequest(phoneNumber, "password1");

            // Act
            using var response = await Client.PostAsJsonAsync("/api/login", request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            var error = Assert.Single(body.GetProperty("errors").EnumerateArray());

            Assert.Equal(nameof(request.PhoneNumber), error.GetProperty("field").GetString());
            Assert.Equal(expectedMessage, error.GetProperty("message").GetString());
        }

        [Fact]
        public async Task LogIn_ReturnsOkResultAndToken()
        {
            // Arrange
            var registerRequest = new RegisterRequest("+11111111111", "password1");
            var registerResponse = await Client.PostAsJsonAsync("/api/register", registerRequest);

            var logInRequest = new LogInRequest(registerRequest.PhoneNumber, registerRequest.Password);

            // Act
            var response = await Client.PostAsJsonAsync("/api/login", logInRequest);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            Assert.True(response.Headers.Contains("Set-Cookie"));

            // Можно достать сами куки
            var cookies = response.Headers.GetValues("Set-Cookie").ToList();
            Assert.Contains(cookies, c => c.StartsWith("access_token="));
            Assert.Contains(cookies, c => c.StartsWith("refresh_token="));
        }

        [Fact]
        public async Task LogIn_ReturnsUnauthorizedResult_WhenCredentialsAreInvalid()
        {
            // Arrange
            var registerRequest = new RegisterRequest("+11111111111", "password1");
            var registerResponse = await Client.PostAsJsonAsync("/api/register", registerRequest);

            var logInRequest = new LogInRequest(registerRequest.PhoneNumber, registerRequest.Password + "invalid");
            var expectedMessage = new InvalidCredentialsException().Message;

            // Act
            var response = await Client.PostAsJsonAsync("/api/login", logInRequest);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Contains(expectedMessage, await response.Content.ReadAsStringAsync());
        }
    }
}
