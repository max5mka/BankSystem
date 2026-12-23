namespace Application.UseCases.Users
{
    public sealed record UserResponse(
        Guid UserId,
        string PhoneNumber
    );
}
