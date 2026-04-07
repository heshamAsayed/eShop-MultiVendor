using Microsoft.AspNetCore.Mvc;

namespace SwiftCart.Controllers
{
    public class ContactController : Controller
    {
        private readonly ILogger<ContactController> _logger;

        public ContactController(ILogger<ContactController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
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
                // TODO: Implement email sending service
                _logger.LogInformation($"Contact message received from {email}: {subject}");

                TempData["Success"] = "Thank you for your message! We'll get back to you within 24 hours.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error sending contact message: {ex.Message}");
                TempData["Error"] = "An error occurred while sending your message. Please try again.";
            }

            return RedirectToAction("Index");
        }
    }
}
