using Api.Abstractions;
using Api.Mappers;
using Contracts.Auth;
using MediatR;
using Microsoft.Extensions.Options;
using Security.Options;

namespace Api.Endpoints.Auth
{
    public class LogInEndpoint : IEndpoint
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/login", async (
                LogInRequest request, 
                ISender sender, 
                HttpContext context,
                IOptions<JwtOptions> jwtSettings,
                CancellationToken ct) =>
            {
                var authResponse = await sender.Send(request.ToCommand(), ct);

                context.Response.Cookies.Append(
                    AuthConstants.AccessTokenCookieName, 
                    authResponse.AccessToken,
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.Add(jwtSettings.Value.AccessTokenExpires) });

                context.Response.Cookies.Append(
                    AuthConstants.RefreshTokenCookieName, 
                    authResponse.RefreshToken,
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.Add(jwtSettings.Value.RefreshTokenExpires) });

                return TypedResults.Ok();
            })
            .AllowAnonymous()
            .WithTags("Auth")
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);
        }
    }
}
