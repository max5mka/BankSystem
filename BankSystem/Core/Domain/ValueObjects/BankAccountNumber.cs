using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public sealed record BankAccountNumber
    {
        public string Value { get; }

        public BankAccountNumber(string value)
        {
            if (value is null || !Regex.IsMatch(value, @"\A[0-9]{20}\z"))
                throw new ArgumentException("Number must contain 20 digits [0-9].", nameof(value));

            Value = value;
        }

        public override string ToString() => Value;
    }
}
