using Domain.Entities.Common;

namespace Persistence.Entities.Accounts
{
    internal sealed class AccountEntity : IHasUpdatedAt
    {
        public required Guid Id { get; set; }
        public required byte[] PhoneNumberCiphertext { get; set; }
        public required byte[] PhoneNumberNonce { get; set; }
        public required byte[] PhoneNumberTag { get; set; }
        public required byte[] PhoneNumberHash { get; set; }
        public required string HashedPassword { get; set; }
        public required DateTimeOffset CreatedAt { get; set; }
        public required DateTimeOffset? UpdatedAt { get; set; }
    }
}
