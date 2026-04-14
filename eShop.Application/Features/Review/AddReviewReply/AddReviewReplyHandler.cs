using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Reviews;

namespace eShop.Application.Features.Review.AddReviewReply
{
    public class AddReviewReplyHandler(IReviewService reviewService)
        : IRequestHandler<AddReviewReplyCommand, ServiceResponse<GetReviewReplyDto>>
    {
        public Task<ServiceResponse<GetReviewReplyDto>> Handle(AddReviewReplyCommand request, CancellationToken cancellationToken)
        {
            return reviewService.AddReplyToReviewAsync(request.ReviewId, request.UserId, request.ReplyDto);
        }
    }
}
