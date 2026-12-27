using Domain.Entities.Common;
using Domain.Enums;
using Domain.Exceptions.BankAccount;
using Domain.ValueObjects;

namespace Domain.Entities.BankAccounts
{
    public class BankAccount : BaseEntity
    {
        public BankAccount(BankAccountNumber number, Guid userId)
        {
            Number = number
                ?? throw new ArgumentNullException(nameof(number));

            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty", nameof(userId));

            UserId = userId;
        }

        public BankAccountNumber Number { get; }

        public Money Balance { get; private set; } = Money.Zero;

        public BankAccountStatus Status { get; private set; } = BankAccountStatus.Active;

        public DateTimeOffset? BlockedAt { get; private set; }

        public DateTimeOffset? ClosedAt { get; private set; }

        public Guid UserId { get; }


        public void Deposit(Money amount)
        {
            EnsureActive();
            EnsurePositiveAmount(amount);

            Balance += amount;
        }

        public void Withdraw(Money amount)
        {
            EnsureActive();
            EnsurePositiveAmount(amount);
            EnsureSufficientFunds(amount);

            Balance -= amount;
        }

        public void Block()
        {
            EnsureActive();
            Status = BankAccountStatus.Blocked;
            BlockedAt = DateTimeOffset.UtcNow;
        }

        public void Unblock()
        {
            EnsureBlocked();
            Status = BankAccountStatus.Active;
            BlockedAt = null;
        }

        public void Close()
        {
            EnsureActive();
            EnsureZeroBalance();

            Status = BankAccountStatus.Closed;
            ClosedAt = DateTimeOffset.UtcNow;
        }

        private void EnsureActive()
        {
            if (Status != BankAccountStatus.Active)
                throw new BankAccountNotActiveException(Id);
        }

        private void EnsureBlocked()
        {
            if (Status != BankAccountStatus.Blocked)
                throw new BankAccountNotBlockedException(Id);
        }

        private void EnsurePositiveAmount(Money amount)
        {
            if (amount == Money.Zero)
                throw new InvalidTransactionAmountException();
        }

        private void EnsureSufficientFunds(Money amount)
        {
            if (Balance < amount)
                throw new InsufficientFundsException();
        }

        private void EnsureZeroBalance()
        {
            if (Balance != Money.Zero)
                throw new NonZeroBalanceException(Id);
        }
    }
}
