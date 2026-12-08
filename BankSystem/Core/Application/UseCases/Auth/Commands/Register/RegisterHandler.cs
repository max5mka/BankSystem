using Application.Abstractions;
using Application.UseCases.Accounts;
using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Exceptions.Account;
using FluentValidation;
using MediatR;

namespace Application.UseCases.Auth.Commands.Register
{
    public class RegisterHandler(
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IValidator<RegisterCommand> validator
    ) : IRequestHandler<RegisterCommand>
    {
        public async Task Handle(RegisterCommand command, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(command, ct);

            var accountExists = await accountRepository.ExistsAsync(command.Login, ct);
            if (accountExists)
                throw new AccountAlreadyExistsException(command.Login);

            var hashedPassword = passwordHasher.Generate(command.Password);
            var account = await accountRepository.AddAsync(command.ToAccount(hashedPassword), ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
