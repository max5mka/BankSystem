using Abstractions;
using Domain.ValueObjects;
using Microsoft.Extensions.Options;
using Security.Options;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
    internal class PhoneNumberEncryptionService(
        IOptions<PhoneNumberProtectionOptions> options) : IPhoneNumberEncryptionService
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;
        private readonly byte[] _key = Convert.FromBase64String(options.Value.EncryptionKey);

        public EncryptedPhoneNumber Encrypt(
            PhoneNumber phoneNumber,
            Guid accountId,
            byte[] phoneNumberHash)
        {
            var nonce = RandomNumberGenerator.GetBytes(NonceSize);
            var plaintext = Encoding.UTF8.GetBytes(phoneNumber.Value);

            var ciphertext = new byte[plaintext.Length];
            var tag = new byte[TagSize];
            byte[] associatedData = CreateAssociatedData(accountId, phoneNumberHash);

            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plaintext, ciphertext, tag, associatedData);

            return new EncryptedPhoneNumber(ciphertext, nonce, tag);
        }

        public PhoneNumber Decrypt(
            EncryptedPhoneNumber encryptedPhoneNumber, 
            Guid accountId, 
            byte[] phoneNumberHash)
        {
            var plaintext = new byte[encryptedPhoneNumber.Ciphertext.Length];
            byte[] associatedData = CreateAssociatedData(accountId, phoneNumberHash);

            using var aes = new AesGcm(_key, TagSize);
            aes.Decrypt(
                encryptedPhoneNumber.Nonce,
                encryptedPhoneNumber.Ciphertext,
                encryptedPhoneNumber.Tag,
                plaintext,
                associatedData);

            return new PhoneNumber(
                Encoding.UTF8.GetString(plaintext));
        }

        private static byte[] CreateAssociatedData(Guid accountId, byte[] phoneNumberHash)
        {
            return [.. accountId.ToByteArray(), .. phoneNumberHash];
        }
    }
}
