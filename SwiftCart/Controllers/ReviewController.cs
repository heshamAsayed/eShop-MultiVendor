using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Features.Review.AddReviewReply;
using SwiftCart.Application.Features.Review.CreateReview;
using SwiftCart.Models.Reviews;
using System.Security.Claims;

namespace SwiftCart.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ReviewController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(CreateReviewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            model.UserId = userId;
            var dto = _mapper.Map<CreateReviewDto>(model);
            var result = await _mediator.Send(new CreateReviewCommand(userId, dto));

            if (!result.IsSuccess)
                TempData["Error"] = result.Message ?? "Could not add your review.";
            else
                TempData["Success"] = result.Message ?? "Thank you for your review.";

            return RedirectToAction("Details", "Product", new { id = model.ProductId });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReply(string productId, CreateReviewReplyModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            model.UserId = userId;
            var dto = _mapper.Map<CreateReviewReplyDto>(model);
            dto.ReviewId = model.ReviewId;
            dto.UserId = userId;

            var result = await _mediator.Send(new AddReviewReplyCommand(model.ReviewId, userId, dto));

            if (!result.IsSuccess)
                TempData["Error"] = result.Message ?? "Could not post your reply.";
            else
                TempData["Success"] = result.Message ?? "Reply posted.";

            return RedirectToAction("Details", "Product", new { id = productId });
        }
    }
}
