using Domain.Exceptions.Common;

namespace Domain.Exceptions.BankAccount
{
    public sealed class InvalidTransactionAmountException()
        : ConflictException("Invalid transaction amount.");
}
