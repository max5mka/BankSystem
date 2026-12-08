using Application.UseCases.Auth.Commands.Register;
using Domain.Entities.Accounts;

namespace Application.UseCases.Accounts
{
    public static class AccountsMapper
    {
        public static AccountResponse ToResponse(this Account account)
        {
            return new AccountResponse(
                account.Id,
                account.Login
            );
        }

        public static Account ToAccount(this RegisterCommand command, string hashedPassword)
        {
            return new Account(
                command.Login,
                hashedPassword
            );
        }
    }
}
