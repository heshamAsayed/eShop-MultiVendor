using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Models.Product;

namespace SwiftCart.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(
            ILogger<ProductController> logger,
            IProductService productService,
            IMapper mapper)
        {
            _logger = logger;
            _productService = productService;
            _mapper = mapper;
        }

        #region Public Actions (users)

        // GET: /Product
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _productService.GetProductsAsync();

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["Error"] = "No products found.";
                return View(new List<GetProducts>());
            }

            var products = _mapper.Map<List<GetProducts>>(result.Data);
            return View(products);
        }

        // GET: /Product/Category/{categoryName}
        [HttpGet]
        public async Task<IActionResult> GetProductsByCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return BadRequest("Category name is required.");

            var result = await _productService.GetProductsByCategoryNameAsync(categoryName);

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["Error"] = $"No products found in category: {categoryName}";
                return View("Index", new List<GetProducts>());
            }

            var products = _mapper.Map<List<GetProducts>>(result.Data);
            return View("Index", products);
        }

        // GET: /Product/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var result = await _productService.GetProductById(id);

            if (!result.IsSuccess || result.Data == null)
                return NotFound($"Product with ID {id} not found.");

            var product = _mapper.Map<GetProduct>(result.Data);
            return View(product);
        }

        #endregion

        #region Admin Actions (CRUD)

        // GET: Show Fomr Add
        [HttpGet]
        public IActionResult AddProduct()
        {
            return View(new AddProduct());
        }

        // POST: Adding
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(AddProduct model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var createDto = _mapper.Map<CreateProduct>(model);
                var result = await _productService.CreateProduct(createDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "Product added successfully!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", result.Message ?? "Failed to add product.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding new product");
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            }

            return View(model);
        }

        // GET:  Show Form Update
        [HttpGet]
        public async Task<IActionResult> EditProduct(Guid id)
        {
            var result = await _productService.GetProductById(id);

            if (!result.IsSuccess || result.Data == null)
                return NotFound();

            var model = _mapper.Map<EditProduct>(result.Data);
            return View(model);
        }

        // POST: Updateing
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(EditProduct model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var updateDto = _mapper.Map<UpdateProduct>(model);
                var result = await _productService.UpdateProduct(updateDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "Product updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", result.Message ?? "Failed to update product.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating product");
                ModelState.AddModelError("", "An unexpected error occurred.");
            }

            return View(model);
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            try
            {
                var result = await _productService.DeleteProduct(id);

                if (result.IsSuccess)
                    TempData["Success"] = "Product deleted successfully!";
                else
                    TempData["Error"] = result.Message ?? "Failed to delete product.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting product");
                TempData["Error"] = "An error occurred while deleting the product.";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}