using MediatR;
using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Profile.GetProfileSummary
{
    /// <summary>
    /// Query ?????? ??? ???? ????? ??????
    /// </summary>
    public class GetProfileSummaryQuery : IRequest<ServiceResponse<ProfileSummaryDto>>
    {
        public string UserId { get; set; }

        public GetProfileSummaryQuery(string userId)
        {
            UserId = userId;
        }
    }
}
