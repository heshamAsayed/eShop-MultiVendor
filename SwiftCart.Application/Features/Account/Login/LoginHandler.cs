using MediatR;
using SwiftCart.Application.Services.Interfaces.Auth;


namespace SwiftCart.Application.Features.Account.Login
{
    public class LoginHandler(
        IAuthService _authService
        ) : IRequestHandler<LoginCommand, bool>
    {

        public async Task<bool> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            //var res = await _authService.LoginAsync(request.model);
            var result = await _authService.SignInAsync(request.model);
            return result;

        }
    }
}
