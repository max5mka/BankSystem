using Domain.Abstractions.Repositories;
using MediatR;

namespace Application.UseCases.Cards.Queries.GetAll
{
    internal class GetAllByUserIdHandler(
        ICardRepository cardRepository
    ) : IRequestHandler<GetAllByUserIdQuery, IReadOnlyList<CardResponse>>
    {
        public async Task<IReadOnlyList<CardResponse>> Handle(GetAllByUserIdQuery request, CancellationToken ct)
        {
            // TODO check cache

            var result = (await cardRepository.GetAllByUserIdAsync(request.UserId, ct))
                .Select(card => card.ToCardResponse())
                .ToList();

            // TODO add list (CardResponse) to cache

            return result;
        }
    }
}
