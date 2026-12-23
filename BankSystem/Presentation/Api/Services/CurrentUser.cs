using Application.Abstractions;
using Domain.Exceptions.Common;
using System.Security.Claims;

namespace Api.Services
{
    public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
    {
        public Guid Id
        {
            get
            {
                var userId = accessor.HttpContext?.User
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userId, out var id) || id == Guid.Empty)
                    throw new UnauthorizedException("Invalid user identifier");

                return id;
            }
        }
    }
}
