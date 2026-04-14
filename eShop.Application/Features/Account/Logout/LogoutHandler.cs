using MediatR;
using eShop.Application.Services.Interfaces.Auth;

namespace eShop.Application.Features.Account.Logout
{
    public class LogoutHandler(IAuthService _authService) : IRequestHandler<LogoutQuery>
    {
        public async Task Handle(LogoutQuery request, CancellationToken cancellationToken)
        {
            _authService.SignOutAsync();
        }

    }
}
