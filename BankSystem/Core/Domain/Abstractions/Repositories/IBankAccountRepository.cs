using Domain.Entities.BankAccounts;

namespace Domain.Abstractions.Repositories
{
    public interface IBankAccountRepository
    {
        Task AddAsync(BankAccount bankAccount, CancellationToken ct);

        Task<BankAccount?> GetByIdAsync(Guid bankAccountId, CancellationToken ct);
    }
}
