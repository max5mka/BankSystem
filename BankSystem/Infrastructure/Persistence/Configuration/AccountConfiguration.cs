using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities.Accounts;

namespace Persistence.Configuration
{
    internal class AccountConfiguration : IEntityTypeConfiguration<AccountEntity>
    {
        public void Configure(EntityTypeBuilder<AccountEntity> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.PhoneNumberCiphertext)
                .IsRequired()
                .HasColumnType("varbinary(12)");

            builder.Property(a => a.PhoneNumberNonce)
                .IsRequired()
                .HasColumnType("binary(12)");

            builder.Property(a => a.PhoneNumberTag)
                .IsRequired()
                .HasColumnType("binary(16)");

            builder.Property(a => a.PhoneNumberHash)
                .IsRequired()
                .HasColumnType("binary(32)");

            builder.HasIndex(a => a.PhoneNumberHash)
                .IsUnique();
        }
    }
}
