using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Reviews;
using SwiftCart.Core.Entities.Products.Comments;
using SwiftCart.Core.Interfaces;
using System.Linq;

namespace SwiftCart.Application.Services.Implementation.Reviews
{
    public class ReviewService(IUnitOfWork _unitOfWork, IMapper _mapper) : IReviewService
    {
        public async Task<ServiceResponse<GetReviewDto>> CreateReviewAsync(string userId, CreateReviewDto reviewDto)
        {
            try
            {
                var product = await _unitOfWork.Products.GetByIDAsync(reviewDto.ProductId);
                if (product == null)
                    return ServiceResponse<GetReviewDto>.Failure("Product not found");

                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                    return ServiceResponse<GetReviewDto>.Failure("User not found");

                var review = new Review(product, user, reviewDto.Rating, reviewDto.Comment);
                await _unitOfWork.Reviews.AddAsync(review);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetReviewDto>.Success(_mapper.Map<GetReviewDto>(review), "Review created successfully");

                return ServiceResponse<GetReviewDto>.Failure("Failed to create review");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetReviewDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetReviewDto>> GetReviewByIdAsync(string id)
        {
            try
            {
                var reviews = await _unitOfWork.Reviews.GetAllWithIncludesAsync(r => r.Replies, r => r.User, r => r.Product);
                var review = reviews?.FirstOrDefault(r => r.Id == id);

                if (review == null)
                    return ServiceResponse<GetReviewDto>.Failure("Review not found");

                return ServiceResponse<GetReviewDto>.Success(_mapper.Map<GetReviewDto>(review));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetReviewDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetProductReviewsAsync(string productId)
        {
            try
            {
                var reviews = await _unitOfWork.Reviews.GetAllWithQueryAsync(q =>
                {
                    IQueryable<Review> x = q
                        .Include(r => r.Product)
                        .Include(r => r.User)
                        .Include(r => r.Replies)
                            .ThenInclude(reply => reply.User)
                        .Include(r => r.Replies)
                            .ThenInclude(reply => reply.Replies)
                                .ThenInclude(sub => sub.User)
                        .Where(r => r.Product != null && r.Product.Id == productId);
                    return x;
                });

                var productReviews = reviews?.ToList() ?? new List<Review>();

                if (!productReviews.Any())
                    return ServiceResponse<IEnumerable<GetReviewDto>>.Success(new List<GetReviewDto>(), "No reviews found");

                return ServiceResponse<IEnumerable<GetReviewDto>>.Success(
                    _mapper.Map<IEnumerable<GetReviewDto>>(productReviews),
                    "Reviews retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetReviewDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetUserReviewsAsync(string userId)
        {
            try
            {
                var reviews = await _unitOfWork.Reviews.GetAllWithIncludesAsync(r => r.Replies, r => r.Product);
                var userReviews = reviews?
                    .Where(r => r.User.Id == userId)
                    .ToList() ?? new List<Review>();

                if (!userReviews.Any())
                    return ServiceResponse<IEnumerable<GetReviewDto>>.Success(new List<GetReviewDto>(), "No reviews found");

                return ServiceResponse<IEnumerable<GetReviewDto>>.Success(
                    _mapper.Map<IEnumerable<GetReviewDto>>(userReviews),
                    "Reviews retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetReviewDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetReviewDto>>> GetAllReviewsAsync()
        {
            try
            {
                var reviews = await _unitOfWork.Reviews.GetAllWithIncludesAsync(r => r.Replies, r => r.User, r => r.Product);
                if (reviews == null || !reviews.Any())
                    return ServiceResponse<IEnumerable<GetReviewDto>>.Success(new List<GetReviewDto>(), "No reviews found");

                return ServiceResponse<IEnumerable<GetReviewDto>>.Success(
                    _mapper.Map<IEnumerable<GetReviewDto>>(reviews),
                    "All reviews retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetReviewDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetReviewDto>> UpdateReviewAsync(string reviewId, UpdateReviewDto reviewDto)
        {
            try
            {
                var reviews = await _unitOfWork.Reviews.GetAllWithIncludesAsync(r => r.Replies, r => r.User, r => r.Product);
                var review = reviews?.FirstOrDefault(r => r.Id == reviewId);

                if (review == null)
                    return ServiceResponse<GetReviewDto>.Failure("Review not found");

                review.Comment = reviewDto.Comment;
                _unitOfWork.Reviews.UpdateAsync(review);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<GetReviewDto>.Success(_mapper.Map<GetReviewDto>(review), "Review updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetReviewDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteReviewAsync(string reviewId)
        {
            try
            {
                var review = await _unitOfWork.Reviews.GetByIDAsync(reviewId);
                if (review == null)
                    return ServiceResponse<bool>.Failure("Review not found");

                await _unitOfWork.Reviews.DeleteByIdAsync(reviewId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Review deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete review");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetReviewReplyDto>> AddReplyToReviewAsync(string reviewId, string userId, CreateReviewReplyDto replyDto)
        {
            try
            {
                var reviews = await _unitOfWork.Reviews.GetAllWithIncludesAsync(r => r.Replies);
                var review = reviews?.FirstOrDefault(r => r.Id == reviewId);
                if (review == null)
                    return ServiceResponse<GetReviewReplyDto>.Failure("Review not found");

                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                    return ServiceResponse<GetReviewReplyDto>.Failure("User not found");

                var reply = new ReviewReply(review, user, replyDto.Comment);
                await _unitOfWork.ReviewReplies.AddAsync(reply);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetReviewReplyDto>.Success(_mapper.Map<GetReviewReplyDto>(reply), "Reply added successfully");

                return ServiceResponse<GetReviewReplyDto>.Failure("Failed to add reply");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetReviewReplyDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteReviewReplyAsync(string replyId)
        {
            try
            {
                var reply = await _unitOfWork.ReviewReplies.GetByIDAsync(replyId);
                if (reply == null)
                    return ServiceResponse<bool>.Failure("Reply not found");

                await _unitOfWork.ReviewReplies.DeleteByIdAsync(replyId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Reply deleted successfully")
                    : ServiceResponse<bool>.Failure("Failed to delete reply");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
