using Api.Abstractions;
using Application.UseCases.Auth.Commands.Revoke;
using Contracts.Auth;
using MediatR;
using System.Security.Claims;

namespace Api.Endpoints.Auth
{
    public class RevokeEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/revoke", async Task<IResult> (HttpContext context, ISender sender, CancellationToken ct) =>
            {
                var accountIdStr = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(accountIdStr, out var accountId))
                    return TypedResults.Unauthorized();

                await sender.Send(new RevokeCommand(accountId), ct);

                context.Response.Cookies.Delete(AuthConstants.AccessTokenCookieName);
                context.Response.Cookies.Delete(AuthConstants.RefreshTokenCookieName);

                return TypedResults.Ok();
            })
            .RequireAuthorization()
            .WithTags("Auth")
            .Produces(StatusCodes.Status401Unauthorized);
        }
    }
}
