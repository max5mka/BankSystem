namespace Domain.ValueObjects
{
    public readonly record struct Money
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (amount != decimal.Round(amount, 2))
                throw new ArgumentException(
                    "Amount cannot have more than two decimal places.", nameof(amount));

            Amount = amount;
        }

        public static Money Zero => new Money(0.00m);

        public static Money operator +(Money left, Money right) =>
            new Money(left.Amount + right.Amount);

        public static Money operator -(Money left, Money right) =>
            new Money(left.Amount - right.Amount);

        public static bool operator <(Money left, Money right) =>
            left.Amount < right.Amount;

        public static bool operator >(Money left, Money right) =>
            left.Amount > right.Amount;

        public static bool operator <=(Money left, Money right) =>
            left.Amount <= right.Amount;

        public static bool operator >=(Money left, Money right) =>
            left.Amount >= right.Amount;
    }
}
