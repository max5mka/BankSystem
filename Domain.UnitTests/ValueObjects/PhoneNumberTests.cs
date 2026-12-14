using Domain.ValueObjects;
using Xunit;

namespace Domain.UnitTests.ValueObjects
{
    public class PhoneNumberTests
    {
        [Fact]
        public void Constructor_PreservesValue_WhenNumberIsValid()
        {
            const string value = "+77771234567";

            var phoneNumber = new PhoneNumber(value);

            Assert.Equal(value, phoneNumber.Value);
        }

        [Fact]
        public void Constructor_ThrowsArgumentException_WhenNumberContainsLetter()
        {
            const string value = "+7777123456a";

            Assert.Throws<ArgumentException>(() => new PhoneNumber(value));
        }
    }
}
