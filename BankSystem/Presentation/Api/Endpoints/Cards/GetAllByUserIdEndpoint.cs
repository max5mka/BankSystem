using Api.Abstractions;
using Application.UseCases.Cards;
using Application.UseCases.Cards.Queries.GetAll;
using Domain.Entities.Cards;
using MediatR;

namespace Api.Endpoints.Cards
{
    internal class GetAllByUserIdEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapGet("api/users/{userId:guid}/cards", async (
                Guid userId, 
                ISender sender, 
                CancellationToken ct) =>
            {
                var query = new GetAllByUserIdQuery(userId);
                var result = await sender.Send(query, ct);
                return TypedResults.Ok(result);
            })
            .WithTags(nameof(Card))
            .RequireAuthorization()
            .Produces<IReadOnlyList<CardResponse>>();
        }
    }
}
