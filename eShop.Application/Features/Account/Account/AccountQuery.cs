using MediatR;
using System.Security.Claims;

namespace eShop.Application.Features.Account.Account
{
    public record AccountQuery(ClaimsPrincipal user) : IRequest<bool>;
}
