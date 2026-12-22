using Domain.Entities.Common;
using Domain.ValueObjects;

namespace Domain.Entities.Accounts
{
    public class Account : BaseEntity
    {
        public Account(PhoneNumber phoneNumber, string hashedPassword)
        {
            PhoneNumber = phoneNumber
                ?? throw new ArgumentNullException(nameof(phoneNumber));

            HashedPassword = hashedPassword;
        }

        private Account(
            Guid id,
            PhoneNumber phoneNumber,
            string hashedPassword,
            DateTimeOffset createdAt,
            DateTimeOffset? updatedAt
        ) : base(id, createdAt, updatedAt)
        {
            PhoneNumber = phoneNumber
                ?? throw new ArgumentNullException(nameof(phoneNumber));

            HashedPassword = hashedPassword;
        }

        public PhoneNumber PhoneNumber { get; private set; } = null!;

        public string HashedPassword { get; private set; } = null!;

        public static Account Rehydrate(
            Guid id,
            PhoneNumber phoneNumber,
            string hashedPassword,
            DateTimeOffset createdAt,
            DateTimeOffset? updatedAt
        )
        {
            return new Account(
                id,
                phoneNumber,
                hashedPassword,
                createdAt,
                updatedAt);
        }
    }
}
