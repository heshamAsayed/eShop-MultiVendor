using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.Features.Account.Account;
using SwiftCart.Application.Features.Account.Login;
using SwiftCart.Application.Features.Account.Logout;
using SwiftCart.Application.Features.Account.Register;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Models.Identity;

namespace SwiftCart.Controllers
{
    public class AccountController(
        IMapper _mapper,
        IMediator _mediator,
        IUserService _userService,
        SignInManager<ApplicationUser> _signInManager
     ) : Controller
    {
        public async Task<IActionResult> Index()
        {
            if (await _mediator.Send(new AccountQuery(User)))
                return RedirectToAction("Index", "Home");
            return View("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _mediator.Send(new LoginCommand(_mapper.Map<LoginUserDto>(model)));
            if (result)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError(string.Empty, "Invalid Login Attempt");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register() => View();
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _mediator.Send(new RegisterCommand(_mapper.Map<RegisterDto>(model)));
            if (result.IsSuccess)
                return RedirectToAction("Login", "Account", new { Email = model.Email, Password = model.Password, RememberMe = true });


            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var result = _mediator.Send(new LogoutQuery());
            if (result.IsCompletedSuccessfully)
                return RedirectToAction("Index", "Home");
            return RedirectToAction("Index", "Account");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {

            return View();
        }
    }
}