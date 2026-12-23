using Domain.Entities.Users;
using Domain.ValueObjects;
using System.Collections;

namespace Api.IntegrationTests.TestData
{
    public class UsersData : IEnumerable<object[]>
    {
        public static readonly List<User> Users = new List<User>
        {
            new User(new PhoneNumber("+11111111111"), "hashedPassword1"),
            new User(new PhoneNumber("+22222222222"), "hashedPassword2"),
            new User(new PhoneNumber("+33333333333"), "hashedPassword3")
        };

        public IEnumerator<object[]> GetEnumerator()
        {
            return Users.Select(ta => (object[])[ta]).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public static User GetRandomUser()
        {
            return Users[Random.Shared.Next(Users.Count)];
        }
    }
}
