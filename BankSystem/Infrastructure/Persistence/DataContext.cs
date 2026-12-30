using Microsoft.EntityFrameworkCore;
using Domain.Abstractions;
using Domain.Entities.Cards;
using Domain.Entities.Common;
using Domain.Entities.RefreshTokens;
using Persistence.Entities.Users;
using Domain.Entities.BankAccounts;

namespace Persistence
{
    internal sealed class DataContext(DbContextOptions<DataContext> options) : DbContext(options), IUnitOfWork
    {
        public DbSet<UserEntity> Users { get; init; }
        public DbSet<Card> Cards { get; init; }
        public DbSet<RefreshToken> RefreshTokens { get; init; }
        public DbSet<BankAccount> BankAccounts { get; init; }

        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            foreach (var entry in ChangeTracker.Entries<IHasUpdatedAt>())
            {
                if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = now;
            }

            return base.SaveChangesAsync(ct);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
        }
    }
}
