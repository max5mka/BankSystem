using Domain.Entities.Common;

namespace Domain.Entities.RefreshTokens
{
    public class RefreshToken : BaseEntity
    {
        protected RefreshToken() { }

        public RefreshToken(string token, DateTimeOffset expiresOnUtc, Guid userId)
        {
            Token = token;
            ExpiresOnUtc = expiresOnUtc;
            UserId = userId;
        }

        public string Token { get; private set; } = null!;

        public DateTimeOffset ExpiresOnUtc { get; private set; }

        /*** Relations ***/
        public Guid UserId { get; private set; }

        public void UpdateToken(string newToken, DateTimeOffset newExpiresOnUtc)
        {
            Token = newToken;
            ExpiresOnUtc = newExpiresOnUtc;
        }
    }
}
