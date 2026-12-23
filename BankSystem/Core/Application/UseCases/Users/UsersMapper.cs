using Domain.Entities.Users;

namespace Application.UseCases.Users
{
    public static class UsersMapper
    {
        public static UserResponse ToResponse(this User user)
        {
            return new UserResponse(
                user.Id,
                user.PhoneNumber.Value
            );
        }
    }
}
