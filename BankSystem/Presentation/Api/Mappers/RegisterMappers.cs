using Application.UseCases.Auth.Commands.Register;
using Contracts.Auth;

namespace Api.Mappers
{
    public static class RegisterMappers
    {
        public static RegisterCommand ToCommand(this RegisterRequest request)
        {
            return new RegisterCommand(request.PhoneNumber, request.Password);
        }
    }
}
