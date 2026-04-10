using MediatR;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Profile.GetProfileSummary
{
    /// <summary>
    /// Query ?????? ??? ???? ????? ??????
    /// </summary>
    public class GetProfileSummaryQuery : IRequest<ServiceResponse<object>>
    {
        public string UserId { get; set; }

        public GetProfileSummaryQuery(string userId)
        {
            UserId = userId;
        }
    }
}
