using Domain.Exceptions.Common;

namespace Domain.Exceptions.BankAccount
{
    public sealed class InsufficientFundsException()
        : ConflictException("Insufficient funds.");
}
