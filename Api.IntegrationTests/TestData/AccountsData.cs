using Domain.Entities.Accounts;
using Domain.ValueObjects;
using System.Collections;

namespace Api.IntegrationTests.TestData
{
    public class AccountsData : IEnumerable<object[]>
    {
        public static readonly List<Account> Accounts = new List<Account>
        {
            new Account(new PhoneNumber("+11111111111"), "hashedPassword1"),
            new Account(new PhoneNumber("+22222222222"), "hashedPassword2"),
            new Account(new PhoneNumber("+33333333333"), "hashedPassword3")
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
