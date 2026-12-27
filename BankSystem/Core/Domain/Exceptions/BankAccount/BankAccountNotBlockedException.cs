using Domain.Exceptions.Common;

namespace Domain.Exceptions.BankAccount
{
    public sealed class BankAccountNotBlockedException(Guid bankAccountId)
        : ConflictException($"Bank account with id: {bankAccountId} is not blocked");
}
