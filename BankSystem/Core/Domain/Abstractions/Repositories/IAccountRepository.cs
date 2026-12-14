using Domain.Entities.Accounts;
using Domain.ValueObjects;

namespace Domain.Abstractions.Repositories
{
    public interface IAccountRepository
    {
        Task<Account> AddAsync(Account account, CancellationToken ct);

        Task<bool> ExistsAsync(PhoneNumber phoneNumber, CancellationToken ct);

        Task<Account?> GetByIdAsync(Guid accountId, CancellationToken ct);

        Task<Account?> GetByPhoneNumberAsync(PhoneNumber phoneNumber, CancellationToken ct);

        Task<IReadOnlyList<Account>> GetAllAsync(int pageSize, int pageNumber, CancellationToken ct);
    }
}
