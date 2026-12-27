using Domain.Entities.BankAccounts;
using Domain.Enums;
using Domain.Exceptions.BankAccount;
using Domain.ValueObjects;
using Xunit;

namespace Domain.UnitTests.Entities.BankAccounts
{
    public class BankAccountTests
    {
        private static readonly BankAccountNumber Number = new("00000000000000000001");

        private static BankAccount CreateAccount() => new(Number, Guid.CreateVersion7());

        [Fact]
        public void Constructor_OpensActiveAccountWithZeroBalance()
        {
            var userId = Guid.CreateVersion7();

            var account = new BankAccount(Number, userId);

            Assert.NotEqual(Guid.Empty, account.Id);
            Assert.Equal(userId, account.UserId);
            Assert.Equal(Number, account.Number);
            Assert.Equal(Money.Zero, account.Balance);
            Assert.Equal(BankAccountStatus.Active, account.Status);
            Assert.Null(account.BlockedAt);
            Assert.Null(account.ClosedAt);
        }

        [Fact]
        public void Constructor_RejectsNullNumber()
        {
            Assert.Throws<ArgumentNullException>("number",
                () => new BankAccount(null!, Guid.CreateVersion7()));
        }

        [Fact]
        public void Constructor_RejectsEmptyUserId()
        {
            Assert.Throws<ArgumentException>("userId", () => new BankAccount(Number, Guid.Empty));
        }

        [Fact]
        public void Deposit_AddsToExistingBalance()
        {
            var account = CreateAccount();
            account.Deposit(new Money(10.99m));

            account.Deposit(new Money(0.01m));

            Assert.Equal(new Money(11m), account.Balance);
        }

        [Fact]
        public void Withdraw_SubtractsAmountFromBalance()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            account.Withdraw(new Money(25.01m));

            Assert.Equal(new Money(74.99m), account.Balance);
        }

        [Fact]
        public void Withdraw_AllowsSpendingEntireBalance()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            account.Withdraw(new Money(100m));

            Assert.Equal(Money.Zero, account.Balance);
        }

        [Fact]
        public void Block_RecordsUtcTimeAndPreservesBalance()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            var before = DateTimeOffset.UtcNow;
            account.Block();
            var after = DateTimeOffset.UtcNow;

            Assert.Equal(BankAccountStatus.Blocked, account.Status);
            Assert.NotNull(account.BlockedAt);
            Assert.Equal(TimeSpan.Zero, account.BlockedAt.Value.Offset);
            Assert.InRange(account.BlockedAt.Value, before, after);
            Assert.Null(account.ClosedAt);
            Assert.Equal(new Money(100m), account.Balance);
        }

        [Fact]
        public void Unblock_RestoresActiveStatusAndClearsBlockTime()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));
            account.Block();

            account.Unblock();

            Assert.Equal(BankAccountStatus.Active, account.Status);
            Assert.Null(account.BlockedAt);
            Assert.Equal(new Money(100m), account.Balance);
        }

        [Fact]
        public void Close_RecordsUtcTimeForEmptyAccount()
        {
            var account = CreateAccount();

            var before = DateTimeOffset.UtcNow;
            account.Close();
            var after = DateTimeOffset.UtcNow;

            Assert.Equal(BankAccountStatus.Closed, account.Status);
            Assert.NotNull(account.ClosedAt);
            Assert.Equal(TimeSpan.Zero, account.ClosedAt.Value.Offset);
            Assert.InRange(account.ClosedAt.Value, before, after);
            Assert.Null(account.BlockedAt);
            Assert.Equal(Money.Zero, account.Balance);
        }

        [Fact]
        public void Deposit_RejectsZeroAmount()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            AssertRejected<InvalidTransactionAmountException>(account, () => account.Deposit(Money.Zero));
        }

        [Fact]
        public void Withdraw_RejectsZeroAmount()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            AssertRejected<InvalidTransactionAmountException>(account, () => account.Withdraw(Money.Zero));
        }

        [Fact]
        public void Withdraw_RejectsInsufficientFunds()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            AssertRejected<InsufficientFundsException>(account, () => account.Withdraw(new Money(100.01m)));
        }

        [Fact]
        public void Close_RejectsNonZeroBalance()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));

            AssertRejected<NonZeroBalanceException>(account, () => account.Close());
        }

        [Fact]
        public void Unblock_RejectsActiveAccount()
        {
            var account = CreateAccount();

            AssertRejected<BankAccountNotBlockedException>(account, () => account.Unblock());
        }

        [Fact]
        public void Deposit_RejectsBlockedAccount()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));
            account.Block();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Deposit(new Money(1m)));
        }

        [Fact]
        public void Withdraw_RejectsBlockedAccount()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));
            account.Block();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Withdraw(new Money(1m)));
        }

        [Fact]
        public void Block_RejectsBlockedAccount()
        {
            var account = CreateAccount();
            account.Deposit(new Money(100m));
            account.Block();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Block());
        }

        [Fact]
        public void Close_RejectsBlockedAccount()
        {
            var account = CreateAccount();
            account.Block();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Close());
        }

        [Fact]
        public void Deposit_RejectsClosedAccount()
        {
            var account = CreateAccount();
            account.Close();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Deposit(new Money(1m)));
        }

        [Fact]
        public void Withdraw_RejectsClosedAccount()
        {
            var account = CreateAccount();
            account.Close();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Withdraw(new Money(1m)));
        }

        [Fact]
        public void Block_RejectsClosedAccount()
        {
            var account = CreateAccount();
            account.Close();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Block());
        }

        [Fact]
        public void Close_RejectsClosedAccount()
        {
            var account = CreateAccount();
            account.Close();

            AssertRejected<BankAccountNotActiveException>(account, () => account.Close());
        }

        [Fact]
        public void Unblock_RejectsClosedAccount()
        {
            var account = CreateAccount();
            account.Close();

            AssertRejected<BankAccountNotBlockedException>(account, () => account.Unblock());
        }

        private static void AssertRejected<TException>(BankAccount account, Action operation)
            where TException : Exception
        {
            var before = (account.Balance, account.Status, account.BlockedAt, account.ClosedAt);

            Assert.Throws<TException>(operation);

            Assert.Equal(before, (account.Balance, account.Status, account.BlockedAt, account.ClosedAt));
        }
    }
}
