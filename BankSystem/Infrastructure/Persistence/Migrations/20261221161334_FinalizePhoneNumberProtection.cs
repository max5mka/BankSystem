using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FinalizePhoneNumberProtection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM Accounts
                    WHERE PhoneNumberCiphertext IS NULL
                       OR PhoneNumberHash IS NULL
                       OR PhoneNumberNonce IS NULL
                       OR PhoneNumberTag IS NULL
                )
                BEGIN
                    THROW 50001, 'Phone number migration is incomplete', 1;
                END
                """);

            migrationBuilder.DropIndex(
                name: "IX_Accounts_PhoneNumber",
                table: "Accounts");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_PhoneNumberHash",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Accounts");

            migrationBuilder.AlterColumn<byte[]>(
                name: "PhoneNumberTag",
                table: "Accounts",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PhoneNumberNonce",
                table: "Accounts",
                type: "binary(12)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(12)",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PhoneNumberHash",
                table: "Accounts",
                type: "binary(32)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(32)",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PhoneNumberCiphertext",
                table: "Accounts",
                type: "varbinary(12)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(12)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_PhoneNumberHash",
                table: "Accounts",
                column: "PhoneNumberHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "This migration cannot be rolled back automatically. " +
                "Restore the database from a backup or perform a reverse data migration.");
        }
    }
}
