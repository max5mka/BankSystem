using Abstractions;
using Domain.ValueObjects;
using Microsoft.Extensions.Options;
using Security.Options;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
    internal class PhoneNumberHasher(
        IOptions<PhoneNumberProtectionOptions> options) : IPhoneNumberHasher
    {
        private readonly byte[] _key = Convert.FromBase64String(options.Value.HashingKey);

        public byte[] ComputeHash(PhoneNumber phoneNumber)
        {
            var phoneNumberBytes = Encoding.UTF8.GetBytes(phoneNumber.Value);

            return HMACSHA256.HashData(_key, phoneNumberBytes);
        }
    }
}
