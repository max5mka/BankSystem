using Domain.Entities.BankAccounts;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities.Users;

namespace Persistence.Configuration
{
    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasKey(ba => ba.Id);

            builder.Property(ba => ba.Number)
                .IsRequired()
                .HasColumnType($"varchar({BankAccountNumber.Length})")
                .HasConversion(
                    number => number.Value,
                    value => new BankAccountNumber(value)
                );

            builder.HasIndex(ba => ba.Number)
                .IsUnique();

            builder.Property(ba => ba.Balance)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasConversion(
                    balance => balance.Amount,
                    value => new Money(value)
                );

            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_BankAccounts_Balance",
                    "[Balance] >= 0");
            });

            builder.Property(ba => ba.Status)
                .IsRequired()
                .HasColumnType("varchar(20)")
                .HasConversion<string>();

            builder.HasOne<UserEntity>()
                .WithMany()
                .HasForeignKey(ba => ba.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
