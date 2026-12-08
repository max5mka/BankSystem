using Microsoft.EntityFrameworkCore;
using Domain.Abstractions;
using Domain.Entities.Accounts;
using Domain.Entities.Cards;
using Domain.Entities.Common;
using Domain.Entities.RefreshTokens;

namespace Persistence
{
    internal sealed class DataContext(DbContextOptions<DataContext> options) : DbContext(options), IUnitOfWork
    {
        public DbSet<Account> Accounts { get; init; }
        public DbSet<Card> Cards { get; init; }
        public DbSet<RefreshToken> RefreshTokens { get; init; }

        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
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
