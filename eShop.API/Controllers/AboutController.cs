using MediatR;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.Features.About.AboutPage;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AboutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/about
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var result = await _mediator.Send(new AboutPageQuery());

                if (result == null)
                    return NotFound(ApiResponse<object>.Fail("About page content not found"));

                return Ok(ApiResponse<object>.SuccessResponse(result, "About page data retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail($"Internal server error: {ex.Message}"));
            }
        }
    }
}





