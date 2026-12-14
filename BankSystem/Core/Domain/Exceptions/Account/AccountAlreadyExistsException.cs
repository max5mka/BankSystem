using Domain.Exceptions.Common;

namespace Domain.Exceptions.Account
{
    public sealed class AccountAlreadyExistsException()
        : ConflictException("Account with the phone number already exists.");
}
