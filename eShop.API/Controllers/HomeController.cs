using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using eShop.API.Models;
using eShop.Application.DTOs.Category;
using eShop.Application.DTOs.Product;
using eShop.Application.Features.Category.GetCategories;
using eShop.Application.Features.Product.Product;

namespace eShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public HomeController(ILogger<HomeController> logger, IMediator mediator, IMapper mapper)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
            if (categories.Data == null)
                return NotFound(ApiResponse<object>.Fail("Not Found Categories"));

            var products = await _mediator.Send(new ProductQuery());
            if (products.Data == null)
                return NotFound(ApiResponse<object>.Fail("Not Found Products"));

            var categoryList = _mapper.Map<IList<GetCategory>>(categories.Data.ToList());
            var productList = _mapper.Map<IList<GetProduct>>(products.Data.ToList());

            var productCounts = productList
                .Where(p => !string.IsNullOrWhiteSpace(p.CategoryId))
                .GroupBy(p => p.CategoryId)
                .ToDictionary(g => g.Key!, g => g.Count());

            foreach (var category in categoryList)
            {
                category.ProductCount = productCounts.ContainsKey(category.Id)
                    ? productCounts[category.Id]
                    : 0;
            }

            var response = new
            {
                Categories = categoryList,
                Products = productList
            };

            return Ok(ApiResponse<object>.SuccessResponse(response, "Home data retrieved successfully"));
        }

        [HttpGet("privacy")]
        public IActionResult Privacy()
        {
            return Ok(ApiResponse<object>.SuccessResponse(null, "Privacy endpoint"));
        }

        [HttpGet("error")]
        public IActionResult Error()
        {
            return StatusCode(500, ApiResponse<object>.Fail("Unexpected error"));
        }
    }
}
