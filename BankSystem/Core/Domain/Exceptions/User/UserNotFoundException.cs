using Domain.Exceptions.Common;

namespace Domain.Exceptions.User
{
    public sealed class UserNotFoundException(Guid userId) :
        NotFoundException($"User with id: {userId} not found.");
}
