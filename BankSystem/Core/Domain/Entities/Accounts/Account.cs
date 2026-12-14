using Domain.Entities.Common;
using Domain.Entities.Cards;
using Domain.ValueObjects;

namespace Domain.Entities.Accounts
{
    public class Account : BaseEntity
    {
        public Account() { }

        public Account(PhoneNumber phoneNumber, string hashedPassword)
        {
            PhoneNumber = phoneNumber
                ?? throw new ArgumentNullException(nameof(phoneNumber));

            HashedPassword = hashedPassword;
        }

        public PhoneNumber PhoneNumber { get; private set; } = null!;

        public string HashedPassword { get; private set; } = null!;

        /*** Relations ***/
        private HashSet<Card> _cards = new HashSet<Card>();
        public IReadOnlyCollection<Card> Cards => _cards;
    }
}
