namespace Security.Options
{
    internal sealed class PhoneNumberProtectionOptions
    {
        public const string SectionName = "PhoneNumberProtection";
        public required string EncryptionKey { get; set; }
        public required string HashingKey { get; set; }
    }
}
