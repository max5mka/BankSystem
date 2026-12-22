using Abstractions;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Persistence.DataMigrations
{
    internal class PhoneNumberDataMigration(
        DataContext context,
        IPhoneNumberHasher hasher,
        IPhoneNumberEncryptionService encryptionService)
    {
        public async Task ExecuteAsync(CancellationToken ct = default)
        {
            var accounts = await context
                .Accounts
                .Where(a => a.PhoneNumberCiphertext == null
                         && a.PhoneNumberHash == null
                         && a.PhoneNumberNonce == null
                         && a.PhoneNumberTag == null)
                .Select(a => new
                {
                    a.Id,
                    PhoneNumber = EF.Property<string>(a, "PhoneNumber")
                })
                .ToListAsync(ct);

            await using var transaction = 
                await context.Database.BeginTransactionAsync(ct);

            try
            {
                foreach (var account in accounts)
                {
                    var phoneNumber = new PhoneNumber(account.PhoneNumber);

                    var phoneNumberHash = hasher.ComputeHash(phoneNumber);

                    var encryptedPhoneNumber = encryptionService
                        .Encrypt(phoneNumber, account.Id, phoneNumberHash);

                    var affectedRows = await context.Accounts
                        .Where(a => a.Id == account.Id
                                 && a.PhoneNumberCiphertext == null
                                 && a.PhoneNumberHash == null
                                 && a.PhoneNumberNonce == null
                                 && a.PhoneNumberTag == null)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                a => a.PhoneNumberHash,
                                phoneNumberHash)
                            .SetProperty(
                                a => a.PhoneNumberCiphertext,
                                encryptedPhoneNumber.Ciphertext)
                            .SetProperty(
                                a => a.PhoneNumberNonce,
                                encryptedPhoneNumber.Nonce)
                            .SetProperty(
                                a => a.PhoneNumberTag,
                                encryptedPhoneNumber.Tag),
                            ct);

                    if (affectedRows != 1)
                        throw new InvalidOperationException(
                            $"Failed to migrate account {account.Id}");
                }

                await VerifyAsync(ct);

                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        private async Task VerifyAsync(CancellationToken ct)
        {
            // получить все записи
            var accounts = await context.Accounts
                .Select(a => new
                {
                    a.Id,
                    PhoneNumber = EF.Property<string>(a, "PhoneNumber"),
                    a.PhoneNumberCiphertext,
                    a.PhoneNumberHash,
                    a.PhoneNumberNonce,
                    a.PhoneNumberTag
                })
                .ToListAsync(ct);

            foreach (var account in accounts)
            {
                if (account.PhoneNumberCiphertext is null ||
                    account.PhoneNumberHash is null ||
                    account.PhoneNumberNonce is null ||
                    account.PhoneNumberTag is null)
                {
                    throw new InvalidOperationException(
                        $"Incomplete phone number protection data for account {account.Id}.");
                }

                var encryptedPhoneNumber = new EncryptedPhoneNumber(
                    account.PhoneNumberCiphertext,
                    account.PhoneNumberNonce,
                    account.PhoneNumberTag);

                var phoneNumber = encryptionService.Decrypt(
                    encryptedPhoneNumber,
                    account.Id,
                    account.PhoneNumberHash);

                var dbPhoneNumber = new PhoneNumber(account.PhoneNumber);

                if (dbPhoneNumber != phoneNumber)
                    throw new InvalidOperationException(
                        $"Phone number mismatch for account {account.Id}.");

                var phoneNumberHash = hasher.ComputeHash(dbPhoneNumber);

                if (!CryptographicOperations.FixedTimeEquals(
                        phoneNumberHash, 
                        account.PhoneNumberHash))
                {
                    throw new InvalidOperationException(
                        $"Phone number hash mismatch for account {account.Id}.");
                }
            }
        }
    }
}
