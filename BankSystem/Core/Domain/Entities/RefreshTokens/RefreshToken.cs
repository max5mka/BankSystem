using Domain.Entities.Accounts;
using Domain.Entities.Common;

namespace Domain.Entities.RefreshTokens
{
    public class RefreshToken : BaseEntity
    {
        protected RefreshToken() { }

        public RefreshToken(string token, DateTimeOffset expiresOnUtc, Guid accountId)
        {
            Token = token;
            ExpiresOnUtc = expiresOnUtc;
            AccountId = accountId;
        }

        public string Token { get; private set; } = null!;

        public DateTimeOffset ExpiresOnUtc { get; private set; }

        /*** Relations ***/
        public Guid AccountId { get; private set; }
        public Account Account { get; private set; } = null!;

        public void UpdateToken(string newToken, DateTimeOffset newExpiresOnUtc)
        {
            Token = newToken;
            ExpiresOnUtc = newExpiresOnUtc;
        }
    }
}
