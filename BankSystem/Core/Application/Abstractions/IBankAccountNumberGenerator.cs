using Domain.ValueObjects;

namespace Application.Abstractions
{
    public interface IBankAccountNumberGenerator
    {
        BankAccountNumber Generate();
    }
}
