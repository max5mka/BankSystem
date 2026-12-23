using Api.IntegrationTests.TestData;
using Application.UseCases.Users;
using Domain.Entities.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.IntegrationTests.Endpoints.Users
{
    public class GetByIdEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Theory]
        [ClassData(typeof(UsersData))]
        public async Task GetById_ReturnsOkResultAndResponse(User user)
        {
            // Arrange
            await Factory.SeedUserAsync(user);
            var authClient = await GetAuthorizedClientAsync(user.Id);

            // Act
            var response = await authClient.GetAsync($"/api/users/{user.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<UserResponse>();

            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
            Assert.Equal(user.PhoneNumber.Value, result.PhoneNumber);
        }

        [Fact]
        public async Task GetById_ReturnsUnauthorized_WhenNotAuthenticated()
        {
            // Arrange
            var userId = Guid.CreateVersion7();

            // Act
            using var response = await Client.GetAsync($"/api/users/{userId}");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetById_ReturnsForbidden_WhenRequestingAnotherUser()
        {
            // Arrange
            var user = UsersData.GetRandomUser();
            await Factory.SeedUserAsync(user);

            var authClient = await GetAuthorizedClientAsync(Guid.CreateVersion7());

            var expectedMessage = "Access denied";

            // Act
            var response = await authClient.GetAsync($"/api/users/{user.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();
            Assert.Contains(expectedMessage, result);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = Guid.CreateVersion7();

            using var authClient = await GetAuthorizedClientAsync(userId);

            var expectedMessage = $"User with id: {userId} not found.";

            // Act
            var response = await authClient.GetAsync($"/api/users/{userId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();
            Assert.Contains(expectedMessage, result);
        }

        [Fact]
        public async Task GetById_ReturnsInternalServerError_WhenCiphertextIsCorrupted()
        {
            // Arrange
            var user = UsersData.GetRandomUser();

            await Factory.SeedUserAsync(user);

            using var authClient = await GetAuthorizedClientAsync(user.Id);

            await using var scope = Factory.Services.CreateAsyncScope();

            var context = scope.ServiceProvider
                .GetRequiredService<DataContext>();

            var ciphertext = await context.Users
                .Where(a => a.Id == user.Id)
                .Select(a => a.PhoneNumberCiphertext)
                .SingleAsync();

            var expectedMessage = "Something went wrong";

            ciphertext[0] ^= 1;

            await context.Users
                .Where(a => a.Id == user.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.PhoneNumberCiphertext, ciphertext));

            // Act
            using var response = await authClient.GetAsync(
                $"/api/users/{user.Id}");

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
            Assert.DoesNotContain(user.PhoneNumber.Value, body);
        }
    }
}
