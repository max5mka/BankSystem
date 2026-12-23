using Api.IntegrationTests.TestData;
using Application.UseCases.Cards;
using Domain.Entities.Cards;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Endpoints.Cards
{
    public class GetAllByUserIdEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task GetAllByUserId_ReturnsOkResultAndListOfUserCards()
        {
            // Arrange
            var user = UsersData.GetRandomUser();
            await Factory.SeedUserAsync(user);
            var authClient = await GetAuthorizedClientAsync(user.Id);

            var testCard1 = CardsData.TestCards[0];
            var testCard2 = CardsData.TestCards[1];

            var cards = new List<Card>
            {
                CardsData.CreateCard(testCard1, user.Id),
                CardsData.CreateCard(testCard2, user.Id)
            };

            await Factory.SeedEntity([.. cards]);

            // Act
            var response = await authClient.GetAsync($"/api/users/{user.Id}/cards");

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<IReadOnlyList<CardResponse>>();

            Assert.NotNull(result);
            Assert.Equal(cards.Count, result.Count);
        }
    }
}
