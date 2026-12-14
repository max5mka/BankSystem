using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public sealed record PhoneNumber
    {
        public string Value { get; }

        public PhoneNumber(string value)
        {
            if (!IsValid(value))
                throw new ArgumentException("Invalid phone number.");

            Value = value;
        }

        public static bool IsValid(string? value)
        {
            return value is not null
                && Regex.IsMatch(value, @"\A\+[0-9]{11}\z");
        }

        public override string ToString() => Value;
    }
}
