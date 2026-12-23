using Api.Abstractions;
using Application.UseCases.Users;
using Application.UseCases.Users.Queries.GetById;
using Domain.Entities.Users;
using MediatR;

namespace Api.Endpoints.Users
{
    internal class GetByIdEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapGet("api/users/{userId:guid}", async (
                Guid userId,
                ISender sender,
                CancellationToken ct) =>
            {
                var query = new GetByIdQuery(userId);
                var result = await sender.Send(query, ct);
                return TypedResults.Ok(result);
            })
            .WithTags(nameof(User))
            .RequireAuthorization()
            .Produces<UserResponse>()
            .Produces(StatusCodes.Status404NotFound);
        }
    }
}
