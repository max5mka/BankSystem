using Domain.ValueObjects;

namespace Abstractions
{
    public interface IPhoneNumberEncryptionService
    {
        EncryptedPhoneNumber Encrypt(PhoneNumber phoneNumber, Guid accountId, byte[] phoneNumberHash);

        PhoneNumber Decrypt(EncryptedPhoneNumber encryptedPhoneNumber, Guid accountId, byte[] phoneNumberHash);
    }
}
