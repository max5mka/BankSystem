using Domain.ValueObjects;
using Xunit;

namespace Domain.UnitTests.ValueObjects
{
    public class BankAccountNumberTests
    {
        [Theory]
        [InlineData("12345678901234567890")]
        [InlineData("00000000000000000001")]
        public void Constructor_PreservesAllTwentyDigits(string value)
        {
            var number = new BankAccountNumber(value);

            Assert.Equal(value, number.Value);
            Assert.Equal(value, number.ToString());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("1234567890123456789")]
        [InlineData("123456789012345678901")]
        [InlineData("1234567890123456789a")]
        [InlineData("1234567890123456789９")]
        [InlineData(" 12345678901234567890")]
        [InlineData("12345678901234567890\n")]
        public void Constructor_RejectsInvalidNumber(string? value)
        {
            Assert.Throws<ArgumentException>("value", () => new BankAccountNumber(value!));
        }

        [Fact]
        public void Equality_DependsOnDigits()
        {
            var first = new BankAccountNumber("00000000000000000001");
            var same = new BankAccountNumber("00000000000000000001");
            var other = new BankAccountNumber("00000000000000000002");

            Assert.Equal(first, same);
            Assert.NotEqual(first, other);
        }
    }
}
