using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Reviews;

namespace eShop.Application.Features.Review.CreateReview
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
