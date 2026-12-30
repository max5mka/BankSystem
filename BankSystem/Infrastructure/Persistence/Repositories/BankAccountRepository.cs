using Domain.Abstractions.Repositories;
using Domain.Entities.BankAccounts;

namespace Persistence.Repositories
{
    internal class BankAccountRepository(DataContext context) : IBankAccountRepository
    {
        public async Task AddAsync(BankAccount bankAccount, CancellationToken ct)
        {
            await context.BankAccounts
                .AddAsync(bankAccount, ct);
        }

        public async Task<BankAccount?> GetByIdAsync(Guid bankAccountId, CancellationToken ct)
        {
            return await context.BankAccounts.FindAsync(bankAccountId, ct);
        }
    }
}
