using Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Entities.Accounts;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Persistence.Mappers;

namespace Persistence.Repositories
{
    internal class AccountRepository(
        DataContext dataContext,
        AccountMapper mapper,
        IPhoneNumberHasher hasher) : IAccountRepository
    {
        public async Task<Account> AddAsync(Account account, CancellationToken ct)
        {
            var entity = mapper.ToEntity(account);

            await dataContext
                .Accounts
                .AddAsync(entity, ct);

            return account;
        }

        public async Task<bool> ExistsAsync(PhoneNumber phoneNumber, CancellationToken ct)
        {
            var phoneNumberHash = hasher.ComputeHash(phoneNumber);

            return await dataContext
                .Accounts
                .AnyAsync(a => a.PhoneNumberHash == phoneNumberHash, ct);
        }

        public Task<IReadOnlyList<Account>> GetAllAsync(int pageSize, int pageNumber, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<Account?> GetByIdAsync(Guid accountId, CancellationToken ct)
        {
            var entity = await dataContext
                .Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == accountId, ct);

            return entity == null 
                ? null
                : mapper.ToDomain(entity);
        }

        public async Task<Account?> GetByPhoneNumberAsync(PhoneNumber phoneNumber, CancellationToken ct)
        {
            var phoneNumberHash = hasher.ComputeHash(phoneNumber);

            var entity = await dataContext
                .Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.PhoneNumberHash == phoneNumberHash, ct);

            return entity == null
                ? null
                : mapper.ToDomain(entity);
        }
    }
}
