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
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IValidator<LogInCommand> validator
    ) : IRequestHandler<LogInCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(LogInCommand command, CancellationToken ct)
        {
            await validator.ValidateAndThrowAsync(command, ct);

            var phoneNumber = new PhoneNumber(command.PhoneNumber);
            var user = await userRepository.GetByPhoneNumberAsync(phoneNumber, ct);
            var result = passwordHasher.Verify(command.Password, user?.HashedPassword ?? string.Empty);
            if (user is null || !result)
                throw new InvalidCredentialsException();

            var accessToken = jwtService.GenerateAccessToken(user.Id);

            var refreshToken = new RefreshToken(
                token: jwtService.GenerateRefreshToken(),
                expiresOnUtc: DateTimeOffset.UtcNow.Add(jwtSettings.RefreshTokenLifetime),
                userId: user.Id);

            await refreshTokenRepository.AddAsync(refreshToken, ct);
            await unitOfWork.SaveChangesAsync(ct);

            return new AuthResponse(accessToken, refreshToken.Token);
        }
    }
}
