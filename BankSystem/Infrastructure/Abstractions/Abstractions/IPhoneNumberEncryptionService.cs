using Domain.ValueObjects;

namespace Abstractions
{
    public interface IPhoneNumberEncryptionService
    {
        EncryptedPhoneNumber Encrypt(PhoneNumber phoneNumber, Guid userId, byte[] phoneNumberHash);

        PhoneNumber Decrypt(EncryptedPhoneNumber encryptedPhoneNumber, Guid userId, byte[] phoneNumberHash);
    }
}
