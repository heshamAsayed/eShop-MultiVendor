using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Contact;
using SwiftCart.Application.Features.Contact.ContactPage;
using SwiftCart.Application.Features.Contact.SendContactMessage;

namespace SwiftCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContactController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/contact
        [HttpGet]
        public async Task<IActionResult> GetContactPage()
        {
            try
            {
                var result = await _mediator.Send(new ContactPageQuery());
                return Ok(ApiResponse<object>.SuccessResponse(result, "Contact page data retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail($"Internal server error: {ex.Message}"));
            }
        }

        // POST: api/contact/send-message
        [HttpPost("send-message")]
        public async Task<IActionResult> SendMessage([FromBody] SendContactMessageDto contactDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Please fill in all required fields correctly."));

            try
            {
                var result = await _mediator.Send(new SendContactMessageCommand(
                    contactDto.FirstName,
                    contactDto.LastName,
                    contactDto.Email,
                    contactDto.Subject,
                    contactDto.Message));

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<object>.Fail(result.Message ?? "An error occurred while sending your message."));

                return Ok(ApiResponse<object>.SuccessResponse(null, result.Message ?? "Message sent successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail("An error occurred while sending your message."));
            }
        }
    }
}