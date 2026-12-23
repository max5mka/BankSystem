using Abstractions;
using Api.IntegrationTests.TestData;
using Contracts.Auth;
using Domain.Exceptions.User;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using System.Net;
using System.Net.Http.Json;
using System.Text;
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
        public async Task Register_ReturnsConflictResult_WhenUserAlreadyExists()
        {
            // Arrange
            var existingUser = UsersData.GetRandomUser();
            await Factory.SeedUserAsync(existingUser);

            var request = new RegisterRequest(existingUser.PhoneNumber.Value, "otherPassword");
            var expectedMessage = new UserAlreadyExistsException().Message;

            // Act
            using var response = await Client.PostAsJsonAsync("/api/register", request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Contains(expectedMessage, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Register_StoresProtectedPhoneNumber()
        {
            // Arrange
            var request = new RegisterRequest("+71111111111", "password1");
            var expectedPhoneNumber = new PhoneNumber(request.PhoneNumber);

            // Act
            using var response = await Client.PostAsJsonAsync("/api/register", request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            await using var scope = Factory.Services.CreateAsyncScope();

            var context = scope.ServiceProvider
                .GetRequiredService<DataContext>();

            var user = await context.Users
                .AsNoTracking()
                .SingleAsync();

            Assert.Equal(12, user.PhoneNumberCiphertext.Length);
            Assert.Equal(12, user.PhoneNumberNonce.Length);
            Assert.Equal(16, user.PhoneNumberTag.Length);
            Assert.Equal(32, user.PhoneNumberHash.Length);

            var plainText = Encoding.UTF8.GetBytes(request.PhoneNumber);
            Assert.False(
                plainText.SequenceEqual(user.PhoneNumberCiphertext));

            var hasher = scope.ServiceProvider
                .GetRequiredService<IPhoneNumberHasher>();

            var expectedHash = hasher.ComputeHash(expectedPhoneNumber);

            Assert.Equal(expectedHash, user.PhoneNumberHash);

            var encryptionService = scope.ServiceProvider
                .GetRequiredService<IPhoneNumberEncryptionService>();

            var encryptedPhoneNumber = new EncryptedPhoneNumber(
                user.PhoneNumberCiphertext,
                user.PhoneNumberNonce,
                user.PhoneNumberTag);

            var phoneNumber = encryptionService
                .Decrypt(encryptedPhoneNumber, user.Id, user.PhoneNumberHash);

            Assert.Equal(expectedPhoneNumber, phoneNumber);
        }
    }
}
