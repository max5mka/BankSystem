using Domain.Entities.Accounts;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasIndex(a => a.PhoneNumber).IsUnique();

            builder.Property(a => a.PhoneNumber)
                .HasConversion(
                    phone => phone.Value,
                    value => new PhoneNumber(value))
                .IsRequired()
                .HasMaxLength(12);

            /*** Relations ***/
            builder.HasMany(a => a.Cards)
                .WithOne(c => c.Account)
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
