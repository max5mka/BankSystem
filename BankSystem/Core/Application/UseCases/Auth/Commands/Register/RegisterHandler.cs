using Application.Abstractions;
using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Entities.Accounts;
using Domain.Exceptions.Account;
using Domain.ValueObjects;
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

            var phoneNumber = new PhoneNumber(command.PhoneNumber);

            var accountExists = await accountRepository.ExistsAsync(phoneNumber, ct);

            if (accountExists)
                throw new AccountAlreadyExistsException();

            var hashedPassword = passwordHasher.Generate(command.Password);

            var account = new Account(phoneNumber, hashedPassword);

            await accountRepository.AddAsync(account, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
