using Api.Abstractions;
using Application.UseCases.Accounts;
using Application.UseCases.Accounts.Queries.GetById;
using Domain.Entities.Accounts;
using MediatR;

namespace Api.Endpoints.Accounts
{
    internal class GetByIdEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapGet("api/accounts/{accountId:guid}", async (
                Guid accountId,
                ISender sender,
                CancellationToken ct) =>
            {
                var query = new GetByIdQuery(accountId);
                var result = await sender.Send(query, ct);
                return TypedResults.Ok(result);
            })
            .WithTags(nameof(Account))
            .RequireAuthorization()
            .Produces<AccountResponse>()
            .Produces(StatusCodes.Status404NotFound);
        }
    }
}
