using Domain.Exceptions.Common;

namespace Domain.Exceptions.Account
{
    public sealed class AccountAlreadyExistsException(string login)
        : ConflictException($"Account with login: {login} already exists.");
}
