using Contracts.Auth;
using Domain.Exceptions.Auth;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Endpoints.Auth
{
    public class LogInEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task LogIn_ReturnsOkResultAndToken()
        {
            // Arrange
            var registerRequest = new RegisterRequest("login", "password1");
            var registerResponse = await Client.PostAsJsonAsync("/api/register", registerRequest);

            var logInRequest = new LogInRequest(registerRequest.Login, registerRequest.Password);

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
            var registerRequest = new RegisterRequest("login", "password1");
            var registerResponse = await Client.PostAsJsonAsync("/api/register", registerRequest);

            var logInRequest = new LogInRequest(registerRequest.Login, registerRequest.Password + "invalid");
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
