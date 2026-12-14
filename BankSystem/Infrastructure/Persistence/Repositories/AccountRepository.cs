using Domain.Abstractions.Repositories;
using Domain.Entities.Accounts;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    internal class AccountRepository(DataContext dataContext) : IAccountRepository
    {
        public async Task<Account> AddAsync(Account account, CancellationToken ct)
        {
            await dataContext
                .Accounts
                .AddAsync(account, ct);
            return account;
        }

        public async Task<bool> ExistsAsync(PhoneNumber phoneNumber, CancellationToken ct)
        {
            return await dataContext
                .Accounts
                .AnyAsync(a => a.PhoneNumber == phoneNumber, ct);
        }

        public Task<IReadOnlyList<Account>> GetAllAsync(int pageSize, int pageNumber, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<Account?> GetByIdAsync(Guid accountId, CancellationToken ct)
        {
            return await dataContext
                .Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == accountId, ct);
        }

        public async Task<Account?> GetByPhoneNumberAsync(PhoneNumber phoneNumber, CancellationToken ct)
        {
            return await dataContext
                .Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.PhoneNumber == phoneNumber, ct);
        }
    }
}
