using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public sealed record BankAccountNumber
    {
        public const int Length = 20;

        public string Value { get; }

        public BankAccountNumber(string value)
        {
            if (!IsValid(value))
                throw new ArgumentException($"Number must contain {Length} digits [0-9].", nameof(value));

            Value = value;
        }

        public static bool IsValid(string value) => 
            value is not null && Regex.IsMatch(value, $@"\A[0-9]{{{Length}}}\z");

        public override string ToString() => Value;
    }
}
