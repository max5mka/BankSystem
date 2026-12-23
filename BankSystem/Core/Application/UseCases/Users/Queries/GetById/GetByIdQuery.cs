using MediatR;

namespace Application.UseCases.Users.Queries.GetById
{
    public sealed record GetByIdQuery(Guid UserId) : IRequest<UserResponse>;
}
