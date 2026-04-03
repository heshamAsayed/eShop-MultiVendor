using MediatR;
using System.Security.Claims;

namespace SwiftCart.Application.Features.Account.Account
{
    public record AccountQuery(ClaimsPrincipal user) : IRequest<bool>;
}
