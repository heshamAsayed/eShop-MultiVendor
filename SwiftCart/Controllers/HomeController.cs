using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Models;
using SwiftCart.Models.Category;
using System.Diagnostics;

namespace SwiftCart.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;
    public HomeController(ILogger<HomeController> logger, ICategoryService categoryService, IMapper mapper)
    {
        _logger = logger;
        _categoryService = categoryService;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var Categories = await _categoryService.GetCategoriesAsync();
        if (Categories.Data == null)
            return NotFound("Not Found Categorues");
        var serviceResponse = _mapper.Map<IEnumerable<GetCategories>>(Categories.Data);
        return View(serviceResponse);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
