using MediatR;
using Microsoft.AspNetCore.Mvc;
using eShop.Application.Features.About.AboutPage;

namespace eShop.Controllers
{
    public class AboutController : Controller
    {
        private readonly IMediator _mediator;

        public AboutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            await _mediator.Send(new AboutPageQuery());
            return View();
        }
    }
}
