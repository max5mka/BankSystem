using Application.Abstractions;
using Application.Exceptions;
using Domain.Abstractions.Repositories;
using MediatR;

namespace Application.UseCases.Cards.Queries.GetAll
{
    internal class GetAllByUserIdHandler(
        ICurrentUser currentUser,
        ICardRepository cardRepository
    ) : IRequestHandler<GetAllByUserIdQuery, IReadOnlyList<CardResponse>>
    {
        public async Task<IReadOnlyList<CardResponse>> Handle(GetAllByUserIdQuery request, CancellationToken ct)
        {
            if (request.UserId != currentUser.Id)
                throw new ForbiddenException();

            // TODO check cache

            var result = (await cardRepository.GetAllByUserIdAsync(request.UserId, ct))
                .Select(card => card.ToCardResponse())
                .ToList();

            // TODO add list (CardResponse) to cache

            return result;
        }
    }
}
