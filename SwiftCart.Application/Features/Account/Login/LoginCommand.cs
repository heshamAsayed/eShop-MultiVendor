using MediatR;
using SwiftCart.Application.DTOs.Identity;


namespace SwiftCart.Application.Features.Account.Login
{
    public record LoginCommand(LoginUserDto model) : IRequest<bool>;
}
