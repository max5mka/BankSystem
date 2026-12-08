using Api.Abstractions;
using Api.Mappers;
using Contracts.Auth;
using MediatR;

namespace Api.Endpoints.Auth
{
    public class RegisterEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/register", async (RegisterRequest request, ISender sender, CancellationToken ct) =>
            {
                await sender.Send(request.ToCommand(), ct);
                return TypedResults.Ok();
            })
            .AllowAnonymous()
            .WithTags("Auth")
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);
        }
    }
}
