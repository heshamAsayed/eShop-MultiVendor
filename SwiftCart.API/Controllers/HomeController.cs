using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SwiftCart.API.Models;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.Features.Product.AddProduct;
using SwiftCart.Application.Features.Product.DeleteProduct;
using SwiftCart.Application.Features.Product.Details;
using SwiftCart.Application.Features.Product.GetProductsByCategory;
using SwiftCart.Application.Features.Product.PostEditProduct;
using SwiftCart.Application.Features.Product.Product;

namespace SwiftCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public HomeController(
            ILogger<HomeController> logger,
            IMediator mediator,
            IMapper mapper)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        // GET: api/products?page=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new ProductQuery());// (page, pageSize));

            if (!result.IsSuccess)
                return NotFound(ApiResponse<object>.Fail("No products found"));

            var data = _mapper.Map<List<GetProduct>>(result.Data);

            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _mediator.Send(new DetailsQuery(id));

            if (!result.IsSuccess)
                return NotFound(ApiResponse<object>.Fail("Product not found"));

            var product = _mapper.Map<GetProduct>(result.Data);

            return Ok(ApiResponse<object>.SuccessResponse(product));
        }

        // GET: api/products/category/electronics
        [HttpGet("category/{categoryName}")]
        public async Task<IActionResult> GetByCategory(string categoryName)
        {
            var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryName));

            if (!result.IsSuccess)
                return NotFound(ApiResponse<object>.Fail("No products found"));

            var data = _mapper.Map<List<GetProduct>>(result.Data);

            return Ok(ApiResponse<object>.SuccessResponse(data));
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProduct dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid data"));

            var result = await _mediator.Send(
                new AddProductCommand(_mapper.Map<CreateProduct>(dto)));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return CreatedAtAction(nameof(GetById),
                new { id = result.Data.Id },
                ApiResponse<object>.SuccessResponse(result.Data, "Created successfully"));
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateProduct dto)
        {
            if (id != dto.Id)
                return BadRequest(ApiResponse<object>.Fail("ID mismatch"));

            var result = await _mediator.Send(
                new PostEditProductCommand(_mapper.Map<UpdateProduct>(dto)));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Updated successfully"));
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediator.Send(new DeleteProductCommand(id));

            if (!result.IsSuccess)
                return BadRequest(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Deleted successfully"));
        }
    }
}