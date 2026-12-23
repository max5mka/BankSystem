using Domain.Abstractions.Repositories;
using Domain.Exceptions.User;
using MediatR;

namespace Application.UseCases.Users.Queries.GetById
{
    internal class GetByIdHandler(
        IUserRepository userRepository
    ) : IRequestHandler<GetByIdQuery, UserResponse>
    {
        public async Task<UserResponse> Handle(GetByIdQuery request, CancellationToken ct)
        {
            var result = await userRepository.GetByIdAsync(request.userId, ct)
                ?? throw new UserNotFoundException(request.userId);

            return result.ToResponse();
        }
    }
}
