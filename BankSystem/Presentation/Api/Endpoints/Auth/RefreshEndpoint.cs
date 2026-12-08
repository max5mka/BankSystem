using Api.Abstractions;
using Application.UseCases.Auth.Commands.Refresh;
using Contracts.Auth;
using MediatR;

namespace Api.Endpoints.Auth
{
    public class RefreshEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/refresh", async Task<IResult> (
                HttpContext context,
                ISender sender,
                CancellationToken ct) =>
            {
                var refreshToken = context.Request.Cookies[AuthConstants.RefreshTokenCookieName];

                if (string.IsNullOrEmpty(refreshToken))
                    return TypedResults.Unauthorized();

                var authResponse = await sender.Send(new RefreshCommand(refreshToken), ct);

                context.Response.Cookies.Append(AuthConstants.AccessTokenCookieName, authResponse.AccessToken);
                context.Response.Cookies.Append(AuthConstants.RefreshTokenCookieName, authResponse.RefreshToken);

                return TypedResults.Ok();
            })
            .AllowAnonymous()
            .WithTags("Auth")
            .Produces(StatusCodes.Status401Unauthorized);
        }
    }
}
