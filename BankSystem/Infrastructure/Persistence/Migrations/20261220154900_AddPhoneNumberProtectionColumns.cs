using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhoneNumberProtectionColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "RefreshTokens",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Cards",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Accounts",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AddColumn<byte[]>(
                name: "PhoneNumberCiphertext",
                table: "Accounts",
                type: "varbinary(12)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "PhoneNumberHash",
                table: "Accounts",
                type: "binary(32)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "PhoneNumberNonce",
                table: "Accounts",
                type: "binary(12)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "PhoneNumberTag",
                table: "Accounts",
                type: "binary(16)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_PhoneNumberHash",
                table: "Accounts",
                column: "PhoneNumberHash",
                unique: true,
                filter: "[PhoneNumberHash] IS NOT NULL");

            migrationBuilder.Sql("""
                UPDATE Accounts
                SET UpdatedAt = NULL
                WHERE UpdatedAt = '0001-01-01T00:00:00+00:00';

                UPDATE Cards
                SET UpdatedAt = NULL
                WHERE UpdatedAt = '0001-01-01T00:00:00+00:00';

                UPDATE RefreshTokens
                SET UpdatedAt = NULL
                WHERE UpdatedAt = '0001-01-01T00:00:00+00:00';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Accounts_PhoneNumberHash",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "PhoneNumberCiphertext",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "PhoneNumberHash",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "PhoneNumberNonce",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "PhoneNumberTag",
                table: "Accounts");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "RefreshTokens",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Cards",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Accounts",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);
        }
    }
}
