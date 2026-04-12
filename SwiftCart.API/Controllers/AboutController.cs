using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.Features.About.AboutPage;

namespace SwiftCart.API.Controllers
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
        public async Task<IActionResult> GetAboutPage()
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





