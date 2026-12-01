using Api.IntegrationTests.TestData;
using Application.UseCases.Cards;
using Domain.Entities.Cards;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Endpoints.Cards
{
    public class GetAllByAccountIdEndpointTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task GetAllByAccountId_ReturnsOkResultAndListOfAccountCards()
        {
            // Arrange
            var account = AccountsData
                .Accounts
                .OrderBy(_ => Random.Shared.Next())
                .First();
            await Factory.SeedEntity(account);

            var testCard1 = CardsData.TestCards[0];
            var testCard2 = CardsData.TestCards[1];

            var cards = new List<Card>
            {
                CardsData.CreateCard(testCard1, account.Id),
                CardsData.CreateCard(testCard2, account.Id)
            };

            await Factory.SeedEntity([.. cards]);

            // Act
            var response = await Client.GetAsync($"/api/accounts/{account.Id}/cards");

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<IReadOnlyList<CardResponse>>();

            Assert.NotNull(result);
            Assert.Equal(cards.Count, result.Count);
        }
    }
}
