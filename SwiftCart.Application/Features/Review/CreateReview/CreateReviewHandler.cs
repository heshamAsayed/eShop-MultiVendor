using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Reviews;

namespace SwiftCart.Application.Features.Review.CreateReview
{
    public class CreateReviewHandler(IReviewService reviewService)
        : IRequestHandler<CreateReviewCommand, ServiceResponse<GetReviewDto>>
    {
        public Task<ServiceResponse<GetReviewDto>> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
        {
            return reviewService.CreateReviewAsync(request.UserId, request.ReviewDto);
        }
    }
}
