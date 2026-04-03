using MediatR;
using SwiftCart.Application.Services.Interfaces.Auth;

namespace SwiftCart.Application.Features.Account.Account
{
    public class AccountHandler(IUserService _userService,IAuthService _authService) : IRequestHandler<AccountQuery, bool>
    {
        public async Task<bool> Handle(AccountQuery request, CancellationToken cancellationToken)
        {
            var user = await _userService.GetCurrentUserAsync();
            return _authService.IsSignedIn(request.user);
        }
    }
}
