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
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetCategoriesAsync();
        if (categories.Data == null)
            return NotFound("Not Found Categories");

        var products = await _productService.GetProductsAsync();
        if (products.Data == null)
            return NotFound("Not Found Products");

        var categoryList = _mapper.Map<IList<GetCategories>>(categories.Data.ToList());
        var productList = _mapper.Map<IList<GetProducts>>(products.Data.ToList());

        var productCounts = productList
            .Where(p => p.CategoryId != null)
            .GroupBy(p => p.CategoryId)
            .ToDictionary(g => g.Key!, g => g.Count());

        foreach (var category in categoryList)
        {
            category.ProductCount = productCounts.ContainsKey(category.Id)
                ? productCounts[category.Id]
                : 0;
        }

        var serviceResponse = new ModelResponse
        {
            Categories = categoryList,
            Products = productList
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
