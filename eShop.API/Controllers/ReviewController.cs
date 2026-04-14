using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Product;
using eShop.Application.Features.Review.AddReviewReply;
using eShop.Application.Features.Review.CreateReview;
using System.Security.Claims;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ReviewController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // POST: api/review/add
        [HttpPost("add")]
        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto model)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _mediator.Send(new CreateReviewCommand(userId, model));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Could not add your review."));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, result.Message ?? "Thank you for your review."));
        }

        // POST: api/review/reply
        [HttpPost("reply")]
        public async Task<IActionResult> AddReply([FromBody] CreateReviewReplyDto model)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            model.UserId = userId;

            var result = await _mediator.Send(new AddReviewReplyCommand(model.ReviewId, userId, model));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message ?? "Could not post your reply."));

            return Ok(ApiResponse<object>.SuccessResponse(result.Data, result.Message ?? "Reply posted successfully."));
        }
    }
}
