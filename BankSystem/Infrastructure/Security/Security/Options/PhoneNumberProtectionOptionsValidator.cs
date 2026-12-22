using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace Security.Options
{
    internal sealed class PhoneNumberProtectionOptionsValidator
        : IValidateOptions<PhoneNumberProtectionOptions>
    {
        public ValidateOptionsResult Validate(string? name, PhoneNumberProtectionOptions options)
        {
            var errors = new List<string>();

            var decodedEncryptionKey = ValidateKey(
                options.EncryptionKey,
                nameof(options.EncryptionKey),
                errors);

            var decodedHashingKey = ValidateKey(
                options.HashingKey,
                nameof(options.HashingKey),
                errors);

            if (errors.Count > 0)
                return ValidateOptionsResult.Fail(errors);

            if (CryptographicOperations.FixedTimeEquals(decodedEncryptionKey, decodedHashingKey))
            {
                return ValidateOptionsResult.Fail(
                    "EncryptionKey and HashingKey must be different");
            }

            return ValidateOptionsResult.Success;
        }

        private static byte[]? ValidateKey(
            string? value,
            string keyName,
            List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errors.Add($"{keyName} is required");
                return null;
            }

            byte[] key;
            try
            {
                key = Convert.FromBase64String(value);
            }
            catch (FormatException)
            {
                errors.Add($"{keyName} must be a valid Base64 string");
                return null;
            }

            if (key.Length != 32)
            {
                errors.Add($"{keyName} must be exactly 32 bytes");
                return null;
            }

            return key;
        }
    }
}
