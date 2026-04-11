using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Reviews;

namespace SwiftCart.Application.Features.Review.AddReviewReply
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
