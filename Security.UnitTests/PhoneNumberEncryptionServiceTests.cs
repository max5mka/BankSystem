using Domain.ValueObjects;
using Security.Options;
using System.Security.Cryptography;

namespace Security.UnitTests
{
    public class PhoneNumberEncryptionServiceTests
    {
        private readonly Guid _accountId = Guid.CreateVersion7();
        private readonly byte[] _testPhoneNumberHash;
        private readonly PhoneNumber _phoneNumber = new PhoneNumber("+77771234567");
        private readonly PhoneNumberHasher _hasher;
        private readonly PhoneNumberEncryptionService _service;

        public PhoneNumberEncryptionServiceTests()
        {
            var encryptionKey = GenerateKey();
            var hashingKey = GenerateKey();

            _service = CreateService(encryptionKey, hashingKey);
            _hasher = CreateHasher(encryptionKey, hashingKey);

            _testPhoneNumberHash = _hasher.ComputeHash(_phoneNumber);
        }

        private static string GenerateKey() =>
            Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32));

        [Fact]
        public void Decrypt_ReturnsOriginalPhoneNumber_AfterEncryption()
        {
            // Arrange
            var encryptedPhoneNumber = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);

            // Act
            var decryptedPhoneNumber = _service.Decrypt(encryptedPhoneNumber, _accountId, _testPhoneNumberHash);

            // Assert
            Assert.Equal(_phoneNumber, decryptedPhoneNumber);
        }

        [Fact]
        public void Encrypt_ReturnsDifferentCiphertexts_ForSamePhoneNumber()
        {
            // Act
            var firstCiphertext = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash).Ciphertext;
            var secondCiphertext = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash).Ciphertext;

            // Assert
            Assert.NotEqual(firstCiphertext, secondCiphertext);
        }

        [Fact]
        public void Encrypt_ReturnsDifferentNonces_ForSamePhoneNumber()
        {
            // Act
            var firstNonce = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash).Nonce;
            var secondNonce = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash).Nonce;

            // Assert
            Assert.NotEqual(firstNonce, secondNonce);
        }

        [Fact]
        public void Decrypt_ThrowsException_WhenNonceIsModified()
        {
            var encrypted = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);
            encrypted.Nonce[0] ^= 1;

            // Act & Assert
            Assert.Throws<AuthenticationTagMismatchException>(() => 
                _service.Decrypt(encrypted, _accountId, _testPhoneNumberHash));
        }

        [Fact]
        public void Decrypt_ThrowsException_WhenCiphertextIsModified()
        {
            // Arrange
            var encrypted = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);
            encrypted.Ciphertext[0] ^= 1;

            // Act & Assert
            Assert.Throws<AuthenticationTagMismatchException>(() => 
                _service.Decrypt(encrypted, _accountId, _testPhoneNumberHash));
        }

        [Fact]
        public void Decrypt_ThrowsException_WhenTagIsModified()
        {
            // Arrange
            var encrypted = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);
            encrypted.Tag[0] ^= 1;

            // Act & Assert
            Assert.Throws<AuthenticationTagMismatchException>(() => 
                _service.Decrypt(encrypted, _accountId, _testPhoneNumberHash));
        }

        [Fact]
        public void Decrypt_ThrowsException_WhenKeyIsDifferent()
        {
            // Arrange
            var hashingKey = GenerateKey();

            var firstService = CreateService(GenerateKey(), hashingKey);
            var secondService = CreateService(GenerateKey(), hashingKey);

            var encrypted = firstService.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);

            // Act & Assert
            Assert.Throws<AuthenticationTagMismatchException>(() => 
                secondService.Decrypt(encrypted, _accountId, _testPhoneNumberHash));
        }

        [Fact]
        public void Decrypt_ThrowsException_WhenAccountIdIsDifferent()
        {
            // Arrange
            var anotherAccountId = Guid.CreateVersion7();

            var encrypted = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);

            // Act & Assert
            Assert.Throws<AuthenticationTagMismatchException>(() => 
                _service.Decrypt(encrypted, anotherAccountId, _testPhoneNumberHash));
        }

        [Fact]
        public void Decrypt_ThrowsException_WhenPhoneNumberHashIsModified()
        {
            // Arrange
            var anotherPhone = new PhoneNumber("+77771234568");
            var anotherNumberHash = _hasher.ComputeHash(anotherPhone);

            var encrypted = _service.Encrypt(_phoneNumber, _accountId, _testPhoneNumberHash);

            // Act & Assert
            Assert.Throws<AuthenticationTagMismatchException>(() =>
                _service.Decrypt(encrypted, _accountId, anotherNumberHash));
        }

        private static PhoneNumberEncryptionService CreateService(string encryptionKey, string hashingKey)
        {
            var settings = new PhoneNumberProtectionOptions
            {
                EncryptionKey = encryptionKey,
                HashingKey = hashingKey
            };

            var options = Microsoft.Extensions.Options.Options.Create(settings);

            return new PhoneNumberEncryptionService(options);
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
