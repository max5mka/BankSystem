using Application.UseCases.Auth.Commands.LogIn;
using Contracts.Auth;

namespace Api.Mappers
{
    public static class LogInMappers
    {
        public static LogInCommand ToCommand(this LogInRequest request)
        {
            return new LogInCommand(request.PhoneNumber, request.Password);
        }
    }
}
