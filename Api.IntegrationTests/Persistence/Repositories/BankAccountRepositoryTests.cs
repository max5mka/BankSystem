using Api.IntegrationTests.TestData;
using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Entities.BankAccounts;
using Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace Api.IntegrationTests.Persistence.Repositories
{
    public class BankAccountRepositoryTests(ApplicationFactory factory) : IntegrationTestBase(factory)
    {
        [Fact]
        public async Task AddAsync_PersistsBankAccountCorrectly()
        {
            // Arrange
            var user = UsersData.GetRandomUser();
            await Factory.SeedUserAsync(user);

            var bankAccount = new BankAccount(
                new BankAccountNumber("00000000000000000001"),
                user.Id);

            bankAccount.Deposit(new Money(1000m));
            bankAccount.Block();

            // Act
            await using var scope1 = Factory.Services.CreateAsyncScope();

            var bankAccountRepository1 = scope1.ServiceProvider
                .GetRequiredService<IBankAccountRepository>();

            var unitOfWork = scope1.ServiceProvider
                .GetRequiredService<IUnitOfWork>();

            await bankAccountRepository1.AddAsync(bankAccount, CancellationToken.None);
            await unitOfWork.SaveChangesAsync();

            await using var scope2 = Factory.Services.CreateAsyncScope();

            var bankAccountRepository2 = scope2.ServiceProvider
                .GetRequiredService<IBankAccountRepository>();

            var savedBankAccount = await bankAccountRepository2
                .GetByIdAsync(bankAccount.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(savedBankAccount);
            Assert.NotSame(bankAccount, savedBankAccount);
            Assert.Equal(bankAccount.Id, savedBankAccount.Id);
            Assert.Equal(bankAccount.UserId, savedBankAccount.UserId);
            Assert.Equal(bankAccount.Number, savedBankAccount.Number);
            Assert.Equal(bankAccount.Balance, savedBankAccount.Balance);
            Assert.Equal(bankAccount.Status, savedBankAccount.Status);
            Assert.Equal(bankAccount.BlockedAt, savedBankAccount.BlockedAt);
            Assert.Equal(bankAccount.ClosedAt, savedBankAccount.ClosedAt);
            Assert.Equal(bankAccount.CreatedAt, savedBankAccount.CreatedAt);
            Assert.Equal(bankAccount.UpdatedAt, savedBankAccount.UpdatedAt);
        }
    }
}
