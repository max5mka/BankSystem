using Domain.Exceptions.Common;

namespace Domain.Exceptions.BankAccount
{
    public sealed class BankAccountNotActiveException(Guid bankAccountId)
        : ConflictException($"Bank account with id: {bankAccountId} is not active");
}
