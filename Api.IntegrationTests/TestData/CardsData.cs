using Domain.Entities.Cards;
using System.Collections;

namespace Api.IntegrationTests.TestData
{
    public record TestCard(string Token, string Last4);

    public class CardsData : IEnumerable<object[]>
    {
        public static readonly List<TestCard> TestCards = new List<TestCard>
        {
            new TestCard("token1", "1111"),
            new TestCard("token2", "2222"),
            new TestCard("token3", "3333")
        };

        public IEnumerator<object[]> GetEnumerator()
        {
            return TestCards.Select(tc => (object[])[tc]).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public static Card CreateCard(TestCard testCard, Guid ownerId)
        {
            return new Card(testCard.Token, testCard.Last4, ownerId);
        }
    }
}
