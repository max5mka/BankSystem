using Domain.Entities.Common;
using Domain.ValueObjects;

namespace Domain.Entities.Users
{
    public class User : BaseEntity
    {
        public User(PhoneNumber phoneNumber, string hashedPassword)
        {
            PhoneNumber = phoneNumber
                ?? throw new ArgumentNullException(nameof(phoneNumber));

            HashedPassword = hashedPassword;
        }

        private User(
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

        public static User Rehydrate(
            Guid id,
            PhoneNumber phoneNumber,
            string hashedPassword,
            DateTimeOffset createdAt,
            DateTimeOffset? updatedAt
        )
        {
            return new User(
                id,
                phoneNumber,
                hashedPassword,
                createdAt,
                updatedAt);
        }
    }
}
