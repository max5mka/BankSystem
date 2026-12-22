using Abstractions;
using Domain.Entities.Accounts;
using Persistence.Entities.Accounts;

namespace Persistence.Mappers
{
    internal class AccountMapper(
        IPhoneNumberHasher hasher,
        IPhoneNumberEncryptionService encryptionService
    )
    {
        public AccountEntity ToEntity(Account account)
        {
            var phoneNumberHash = hasher.ComputeHash(account.PhoneNumber);

            var encryptedPhoneNumber = encryptionService.Encrypt(account.PhoneNumber, account.Id, phoneNumberHash);

            return new AccountEntity
            {
                Id = account.Id,
                PhoneNumberHash = phoneNumberHash,
                PhoneNumberCiphertext = encryptedPhoneNumber.Ciphertext,
                PhoneNumberNonce = encryptedPhoneNumber.Nonce,
                PhoneNumberTag = encryptedPhoneNumber.Tag,
                HashedPassword = account.HashedPassword,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt
            };
        }

        public Account ToDomain(AccountEntity accountEntity)
        {
            var encryptedPhoneNumber = new EncryptedPhoneNumber(
                accountEntity.PhoneNumberCiphertext,
                accountEntity.PhoneNumberNonce,
                accountEntity.PhoneNumberTag
            );

            var phoneNumber = encryptionService.Decrypt(
                encryptedPhoneNumber,
                accountEntity.Id,
                accountEntity.PhoneNumberHash);

            return Account.Rehydrate(
                accountEntity.Id,
                phoneNumber,
                accountEntity.HashedPassword,
                accountEntity.CreatedAt,
                accountEntity.UpdatedAt
            );
        }
    }
}
