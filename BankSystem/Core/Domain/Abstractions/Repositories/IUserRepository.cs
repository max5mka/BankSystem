using Domain.Entities.Users;
using Domain.ValueObjects;

namespace Domain.Abstractions.Repositories
{
    public interface IUserRepository
    {
        Task<User> AddAsync(User user, CancellationToken ct);

        Task<bool> ExistsAsync(PhoneNumber phoneNumber, CancellationToken ct);

        Task<User?> GetByIdAsync(Guid userId, CancellationToken ct);

        Task<User?> GetByPhoneNumberAsync(PhoneNumber phoneNumber, CancellationToken ct);

        Task<IReadOnlyList<User>> GetAllAsync(int pageSize, int pageNumber, CancellationToken ct);
    }
}
