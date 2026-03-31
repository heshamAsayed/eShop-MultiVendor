using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Models;
using SwiftCart.Models.Category;
using SwiftCart.Models.Product;
using System.Diagnostics;

namespace SwiftCart.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;
    private readonly IMapper _mapper;
    public HomeController(ILogger<HomeController> logger, ICategoryService categoryService, IProductService productService, IMapper mapper)
    {
        _logger = logger;
        _categoryService = categoryService;
        _productService = productService;
        _mapper = mapper;
    }

    /// <summary>
    // *****************************************************************************
    #region This Controller Just for Categories and New Products and Offers
    // *****************************************************************************
    /// </summary>

    // Testing For Onther Updated Version
    public async Task<IActionResult> Index()
    {
        var Categories = await _categoryService.GetCategoriesAsync();
        if (Categories.Data == null)
            return NotFound("Not Found Categorues");

        var products = await _productService.GetProductsAsync();
        if (products.Data == null)
            return NotFound("Not Found Products");

        var serviceResponse = new ModelResponse
        {
            Categories = _mapper.Map<IList<GetCategories>>(Categories.Data.ToList()),
            Products = _mapper.Map<IList<GetProducts>>(products.Data.ToList())
        };
        return View(serviceResponse);
    }


    #endregion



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
