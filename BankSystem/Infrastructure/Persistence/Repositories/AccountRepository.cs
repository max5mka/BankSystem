using Domain.Abstractions.Repositories;
using Domain.Entities.Accounts;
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

        public async Task<bool> ExistsAsync(string login, CancellationToken ct)
        {
            return await dataContext
                .Accounts
                .AnyAsync(a => a.Login == login, ct);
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

        public async Task<Account?> GetByLoginAsync(string login, CancellationToken ct)
        {
            return await dataContext
                .Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Login == login, ct);
        }
    }
}
