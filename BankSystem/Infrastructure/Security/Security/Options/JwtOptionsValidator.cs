using Microsoft.Extensions.Options;
using System.Text;

namespace Security.Options
{
    internal sealed class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(options.SecretKey))
            {
                errors.Add("JWT secret key is required.");
            }
            else if (Encoding.UTF8.GetByteCount(options.SecretKey) < 32)
            {
                errors.Add("JWT secret key must be at least 32 bytes.");
            }

            return errors.Count > 0
                ? ValidateOptionsResult.Fail(errors)
                : ValidateOptionsResult.Success;
        }
    }
}
