using Domain.Exceptions.Common;

namespace Domain.Exceptions.BankAccount
{
    public sealed class NonZeroBalanceException(Guid bankAccountId)
        : ConflictException($"Balance of a bank account with id: {bankAccountId} is non zero.");
}
