using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Entities.Users;

namespace Persistence.Configuration
{
    internal class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.ToTable("Users");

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
