using Application.Abstractions;
using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Entities.Users;
using Domain.Exceptions.User;
using Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace Application.UseCases.Auth.Commands.Register
{
    public class RegisterHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IValidator<RegisterCommand> validator
    ) : IRequestHandler<RegisterCommand>
    {
        public async Task Handle(RegisterCommand command, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(command, ct);

            var phoneNumber = new PhoneNumber(command.PhoneNumber);

            var userExists = await userRepository.ExistsAsync(phoneNumber, ct);

            if (userExists)
                throw new UserAlreadyExistsException();

            var hashedPassword = passwordHasher.Generate(command.Password);

            var user = new User(phoneNumber, hashedPassword);

            await userRepository.AddAsync(user, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
