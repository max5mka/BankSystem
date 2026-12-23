using Domain.Exceptions.Common;

namespace Domain.Exceptions.User
{
    public sealed class UserAlreadyExistsException()
        : ConflictException("User with the phone number already exists.");
}
