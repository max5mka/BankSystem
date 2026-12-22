using Domain.ValueObjects;

namespace Abstractions
{
    public interface IPhoneNumberHasher
    {
        byte[] ComputeHash(PhoneNumber phoneNumber);
    }
}
