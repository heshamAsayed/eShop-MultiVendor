using MediatR;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Profile.GetOrdersStats
{
    /// <summary>
    /// Query ?????? ??? ???????? ????????
    /// </summary>
    public class GetOrdersStatsQuery : IRequest<ServiceResponse<object>>
    {
        public string UserId { get; set; }

        public GetOrdersStatsQuery(string userId)
        {
            UserId = userId;
        }
    }
}
