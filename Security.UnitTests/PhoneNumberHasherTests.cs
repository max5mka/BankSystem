using Domain.ValueObjects;
using Security.Options;
using System.Security.Cryptography;

namespace Security.UnitTests
{
    public class PhoneNumberHasherTests
    {
        private readonly PhoneNumberHasher _hasher;

        public PhoneNumberHasherTests()
        {
            _hasher = CreateHasher(GenerateKey(), GenerateKey());
        }

        private static string GenerateKey() =>
            Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32));

        [Fact]
        public void ComputeHash_ReturnsSameHash_ForSamePhoneNumber()
        {
            // Arrange
            var first = new PhoneNumber("+77771234567");
            var second = new PhoneNumber("+77771234567");

            // Act
            var firstHash = _hasher.ComputeHash(first);
            var secondHash = _hasher.ComputeHash(second);

            // Assert
            Assert.Equal(firstHash, secondHash);
        }

        // разные номера дают разные результаты
        [Fact]
        public void ComputeHash_ReturnsDifferentHashes_ForDifferentPhoneNumbers()
        {
            // Arrange
            var first = new PhoneNumber("+77771234567");
            var second = new PhoneNumber("+77771234568");

            // Act
            var firstHash = _hasher.ComputeHash(first);
            var secondHash = _hasher.ComputeHash(second);

            // Assert
            Assert.NotEqual(firstHash, secondHash);
        }

        // длина хэша 32 байта
        [Fact]
        public void ComputeHash_Returns32BytesLength()
        {
            // Arrange
            var phoneNumber = new PhoneNumber("+77771234567");

            // Act
            var hash = _hasher.ComputeHash(phoneNumber);

            // Assert
            Assert.Equal(32, hash.Length);
        }

        [Fact]
        public void ComputeHash_ReturnsDifferentHashes_ForDifferentKeys()
        {
            // Arrange
            var phoneNumber = new PhoneNumber("+77771234567");

            var encryptionKey = GenerateKey();

            var firstHasher = CreateHasher(encryptionKey, GenerateKey());
            var secondHasher = CreateHasher(encryptionKey, GenerateKey());

            // Act
            var firstHash = firstHasher.ComputeHash(phoneNumber);
            var secondHash = secondHasher.ComputeHash(phoneNumber);

            // Assert
            Assert.NotEqual(firstHash, secondHash);
        }

        private static PhoneNumberHasher CreateHasher(string encryptionKey, string hashingKey)
        {
            var settings = new PhoneNumberProtectionOptions
            {
                EncryptionKey = encryptionKey,
                HashingKey = hashingKey
            };

            var options = Microsoft.Extensions.Options.Options.Create(settings);

            return new PhoneNumberHasher(options);
        }
    }
}
