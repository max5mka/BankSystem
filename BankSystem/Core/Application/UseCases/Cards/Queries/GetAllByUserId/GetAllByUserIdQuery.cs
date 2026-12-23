using MediatR;

namespace Application.UseCases.Cards.Queries.GetAll
{
    public sealed record GetAllByUserIdQuery(Guid UserId) : IRequest<IReadOnlyList<CardResponse>>;
}
