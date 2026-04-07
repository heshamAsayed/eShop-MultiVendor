using Microsoft.AspNetCore.Mvc;

namespace SwiftCart.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
