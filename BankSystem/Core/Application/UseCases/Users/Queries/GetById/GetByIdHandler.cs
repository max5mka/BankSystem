using Application.Abstractions;
using Application.Exceptions;
using Domain.Abstractions.Repositories;
using Domain.Exceptions.User;
using MediatR;

namespace Application.UseCases.Users.Queries.GetById
{
    internal class GetByIdHandler(
        ICurrentUser currentUser,
        IUserRepository userRepository
    ) : IRequestHandler<GetByIdQuery, UserResponse>
    {
        public async Task<UserResponse> Handle(GetByIdQuery request, CancellationToken ct)
        {
            if (request.UserId != currentUser.Id)
                throw new ForbiddenException();

            var result = await userRepository.GetByIdAsync(request.UserId, ct)
                ?? throw new UserNotFoundException(request.UserId);

            return result.ToResponse();
        }
    }
}
