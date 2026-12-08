using Api.Abstractions;
using Application.UseCases.Cards;
using Application.UseCases.Cards.Queries.GetAll;
using Domain.Entities.Cards;
using MediatR;

namespace Api.Endpoints.Cards
{
    internal class GetAllByAccountIdEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapGet("api/accounts/{accountId:guid}/cards", async (
                Guid accountId, 
                ISender sender, 
                CancellationToken ct) =>
            {
                var query = new GetAllByAccountIdQuery(accountId);
                var result = await sender.Send(query, ct);
                return TypedResults.Ok(result);
            })
            .WithTags(nameof(Card))
            .RequireAuthorization()
            .Produces<IReadOnlyList<CardResponse>>();
        }
    }
}
