using Abstractions;
using Domain.Entities.Users;
using Persistence.Entities.Users;

namespace Persistence.Mappers
{
    internal class UserMapper(
        IPhoneNumberHasher hasher,
        IPhoneNumberEncryptionService encryptionService
    )
    {
        public UserEntity ToEntity(User user)
        {
            var phoneNumberHash = hasher.ComputeHash(user.PhoneNumber);

            var encryptedPhoneNumber = encryptionService.Encrypt(user.PhoneNumber, user.Id, phoneNumberHash);

            return new UserEntity
            {
                Id = user.Id,
                PhoneNumberHash = phoneNumberHash,
                PhoneNumberCiphertext = encryptedPhoneNumber.Ciphertext,
                PhoneNumberNonce = encryptedPhoneNumber.Nonce,
                PhoneNumberTag = encryptedPhoneNumber.Tag,
                HashedPassword = user.HashedPassword,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public User ToDomain(UserEntity userEntity)
        {
            var encryptedPhoneNumber = new EncryptedPhoneNumber(
                userEntity.PhoneNumberCiphertext,
                userEntity.PhoneNumberNonce,
                userEntity.PhoneNumberTag
            );

            var phoneNumber = encryptionService.Decrypt(
                encryptedPhoneNumber,
                userEntity.Id,
                userEntity.PhoneNumberHash);

            return User.Rehydrate(
                userEntity.Id,
                phoneNumber,
                userEntity.HashedPassword,
                userEntity.CreatedAt,
                userEntity.UpdatedAt
            );
        }
    }
}
