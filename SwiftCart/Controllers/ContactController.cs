using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Features.Contact.ContactPage;
using SwiftCart.Application.Features.Contact.SendContactMessage;

namespace SwiftCart.Controllers
{
    public class ContactController : Controller
    {
        private readonly IMediator _mediator;

        public ContactController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await _mediator.Send(new ContactPageQuery());
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string firstName, string lastName, string email, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Please fill in all required fields.";
                return RedirectToAction("Index");
            }

            try
            {
                var result = await _mediator.Send(new SendContactMessageCommand(firstName, lastName, email, subject, message));
                if (!result.IsSuccess)
                {
                    TempData["Error"] = result.Message ?? "An error occurred while sending your message. Please try again.";
                    return RedirectToAction("Index");
                }

                TempData["Success"] = result.Message;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while sending your message. Please try again.";
            }

            return RedirectToAction("Index");
        }
    }
}
