using Application.Abstractions;
using Domain.ValueObjects;
using System.Security.Cryptography;

namespace Security
{
    internal class BankAccountNumberGenerator : IBankAccountNumberGenerator
    {
        private const string Digits = "0123456789";

        public BankAccountNumber Generate() => new BankAccountNumber(
                RandomNumberGenerator.GetString(Digits, BankAccountNumber.Length));
    }
}
