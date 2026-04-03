using MediatR;
using SwiftCart.Application.Services.Interfaces.Auth;

namespace SwiftCart.Application.Features.Account.Logout
{
    public class LogoutHandler(IAuthService _authService) : IRequestHandler<LogoutQuery>
    {
        public async Task Handle(LogoutQuery request, CancellationToken cancellationToken)
        {
            _authService.SignOutAsync();
        }

    }
}
