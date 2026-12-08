using Domain.Entities.Accounts;
using System.Collections;

namespace Api.IntegrationTests.TestData
{
    public class AccountsData : IEnumerable<object[]>
    {
        public static readonly List<Account> Accounts = new List<Account>
        {
            new Account("test1", "hashedPassword1"),
            new Account("test2", "hashedPassword2"),
            new Account("test3", "hashedPassword3")
        };

        public IEnumerator<object[]> GetEnumerator()
        {
            return Accounts.Select(ta => (object[])[ta]).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public static Account GetRandomAccount()
        {
            return Accounts[Random.Shared.Next(Accounts.Count)];
        }
    }
}
