using Domain.ValueObjects;
using Xunit;

namespace Domain.UnitTests.ValueObjects
{
    public class MoneyTests
    {
        public static TheoryData<decimal> ValidAmounts => new()
        {
            0m, 0.01m, 5m, 5.1m, 10.23m, 15.55000m, decimal.MaxValue
        };

        public static TheoryData<decimal> NegativeAmounts => new()
        {
            -0.01m, -1m, decimal.MinValue
        };

        public static TheoryData<decimal> FractionalKopeckAmounts => new()
        {
            0.001m, 1.234m, 15.555m, 15.999m
        };

        [Theory]
        [MemberData(nameof(ValidAmounts))]
        public void Constructor_PreservesValue_WhenAmountIsValid(decimal amount)
        {
            var money = new Money(amount);

            Assert.Equal(amount, money.Amount);
        }

        [Theory]
        [MemberData(nameof(NegativeAmounts))]
        public void Constructor_ThrowsArgumentOutOfRangeException_WhenAmountIsNegative(decimal amount)
        {
            Assert.Throws<ArgumentOutOfRangeException>("amount", () => new Money(amount));
        }

        [Theory]
        [MemberData(nameof(FractionalKopeckAmounts))]
        public void Constructor_ThrowsArgumentException_WhenAmountContainsFractionOfKopeck(decimal amount)
        {
            Assert.Throws<ArgumentException>("amount", () => new Money(amount));
        }

        [Fact]
        public void Zero_EqualsDefaultMoney()
        {
            Assert.Equal(0m, Money.Zero.Amount);
            Assert.Equal(default(Money), Money.Zero);
        }

        [Fact]
        public void Addition_ReturnsSumWithoutChangingOperands()
        {
            var left = new Money(10.99m);
            var right = new Money(0.02m);

            var sum = left + right;

            Assert.Equal(11.01m, sum.Amount);
            Assert.Equal(10.99m, left.Amount);
            Assert.Equal(0.02m, right.Amount);
        }

        [Fact]
        public void Addition_ThrowsOverflowException_WhenSumExceedsDecimalRange()
        {
            var maximum = new Money(decimal.MaxValue);

            Assert.Throws<OverflowException>(() => maximum + new Money(1m));
        }

        [Fact]
        public void Subtraction_ReturnsDifferenceWithoutChangingOperands()
        {
            var left = new Money(10m);
            var right = new Money(0.01m);

            var difference = left - right;

            Assert.Equal(9.99m, difference.Amount);
            Assert.Equal(10m, left.Amount);
            Assert.Equal(0.01m, right.Amount);
        }

        [Fact]
        public void Subtraction_ReturnsZero_WhenAmountsAreEqual()
        {
            var amount = new Money(12.34m);

            Assert.Equal(Money.Zero, amount - amount);
        }

        [Fact]
        public void Subtraction_ThrowsArgumentOutOfRangeException_WhenResultWouldBeNegative()
        {
            var amount = new Money(1m);

            Assert.Throws<ArgumentOutOfRangeException>(() => amount - new Money(1.01m));
        }

        [Fact]
        public void AddingOrSubtractingZero_PreservesAmount()
        {
            var amount = new Money(15.50m);

            Assert.Equal(amount, amount + Money.Zero);
            Assert.Equal(amount, Money.Zero + amount);
            Assert.Equal(amount, amount - Money.Zero);
        }

        [Fact]
        public void Comparison_OrdersAmountsOneKopeckApart()
        {
            var smaller = new Money(9.99m);
            var larger = new Money(10m);

            Assert.True(smaller < larger);
            Assert.True(smaller <= larger);
            Assert.True(larger > smaller);
            Assert.True(larger >= smaller);

            Assert.False(smaller > larger);
            Assert.False(smaller >= larger);
            Assert.False(larger < smaller);
            Assert.False(larger <= smaller);
            Assert.False(smaller == larger);
            Assert.True(smaller != larger);
        }

        [Fact]
        public void Comparison_TreatsEqualAmountsWithDifferentScalesAsEqual()
        {
            var left = new Money(5.1m);
            var right = new Money(5.10m);

            Assert.Equal(left, right);
            Assert.True(left == right);
            Assert.False(left != right);
            Assert.False(left < right);
            Assert.False(left > right);
            Assert.True(left <= right);
            Assert.True(left >= right);
        }
    }
}
