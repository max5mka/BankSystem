using Application.Abstractions;
using Domain.Abstractions;
using Domain.Abstractions.Repositories;
using Domain.Entities.RefreshTokens;
using Domain.Exceptions.Auth;
using Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace Application.UseCases.Auth.Commands.LogIn
{
    public class LogInHandler(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        IJwtOptions jwtSettings,
        IPasswordHasher passwordHasher,
        IAccountRepository accountRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IValidator<LogInCommand> validator
    ) : IRequestHandler<LogInCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(LogInCommand command, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(command, ct);

            var phoneNumber = new PhoneNumber(command.PhoneNumber);
            var account = await accountRepository.GetByPhoneNumberAsync(phoneNumber, ct);
            var result = passwordHasher.Verify(command.Password, account?.HashedPassword ?? string.Empty);
            if (account is null || !result)
                throw new InvalidCredentialsException();

            var accessToken = jwtService.GenerateAccessToken(account.Id);

            var refreshToken = new RefreshToken(
                token: jwtService.GenerateRefreshToken(),
                expiresOnUtc: DateTimeOffset.UtcNow.Add(jwtSettings.RefreshTokenLifetime),
                accountId: account.Id);

            await refreshTokenRepository.AddAsync(refreshToken, ct);
            await unitOfWork.SaveChangesAsync(ct);

            return new AuthResponse(accessToken, refreshToken.Token);
        }
    }
}
