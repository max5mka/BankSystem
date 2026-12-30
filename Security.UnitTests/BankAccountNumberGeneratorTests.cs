namespace Security.UnitTests
{
    public class BankAccountNumberGeneratorTests
    {
        [Fact]
        public void Generate_ReturnsCorrectBankAccountNumber()
        {
            var generator = new BankAccountNumberGenerator();

            var bankAccountNumber = generator.Generate();

            Assert.Matches(@"\A[0-9]{20}\z", bankAccountNumber.Value);

        }
    }
}
