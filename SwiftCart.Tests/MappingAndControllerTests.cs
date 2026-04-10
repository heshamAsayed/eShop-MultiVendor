using FluentAssertions;
using Moq;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.API.Controllers;

namespace SwiftCart.Tests
{
    /// <summary>
    /// Unit Tests for Cart Controller (Using MediatR)
    /// </summary>
    public class CartControllerTests
    {
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IMediator> _mockMediator;
        private readonly Mock<ILogger<CartController>> _mockLogger;
        private readonly CartController _controller;

        public CartControllerTests()
        {
            _mockMapper = new Mock<IMapper>();
            _mockMediator = new Mock<IMediator>();
            _mockLogger = new Mock<ILogger<CartController>>();

            _controller = new CartController(
                _mockMapper.Object,
                _mockMediator.Object,
                _mockLogger.Object
            );

            SetupControllerContext();
        }

        private void SetupControllerContext()
        {
            // ? ????? Claims ???????? ??????
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "USER001"),
                new Claim(ClaimTypes.Name, "Test User"),
                new Claim(ClaimTypes.Email, "test@example.com")
            };

            // ? ????? Identity ?? AuthenticationType
            var identity = new ClaimsIdentity(claims, "TestAuthType");

            // ? ????? ClaimsPrincipal
            var claimsPrincipal = new ClaimsPrincipal(identity);

            // ? ????? HttpContext ??????
            var httpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            };

            // ? ??? ???????? ?? ControllerContext
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        [Fact]
        public async Task GetCart_Should_Return_OK_When_User_Valid()
        {
            // Arrange
            var cartDto = new GetCartDto 
            { 
                Id = "CART001", 
                UserId = "USER001", 
                Items = new List<GetCartItemDto>(), 
                TotalPrice = 0 
            };

            _mockMediator
                .Setup(x => x.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ServiceResponse<GetCartDto> { IsSuccess = true, Data = cartDto } as object);

            // Act
            var result = await _controller.GetCart();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task GetCartCount_Should_Return_OK_With_Count()
        {
            // Arrange
            _mockMediator
                .Setup(x => x.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ServiceResponse<int> { IsSuccess = true, Data = 5 } as object);

            // Act
            var result = await _controller.GetCartCount();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task AddProduct_Should_Return_OK_When_Valid()
        {
            // Arrange
            var dto = new CreateCartDto { ProductId = "PROD001" };
            var cartDto = new GetCartDto { Id = "CART001", UserId = "USER001" };

            _mockMediator
                .Setup(x => x.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ServiceResponse<GetCartDto> { IsSuccess = true, Data = cartDto } as object);

            // Act
            var result = await _controller.AddProduct(dto);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task AddProduct_Should_Return_BadRequest_When_ProductId_Empty()
        {
            // Arrange
            var dto = new CreateCartDto { ProductId = "" };

            // Act
            var result = await _controller.AddProduct(dto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task RemoveProduct_Should_Return_OK_When_Valid()
        {
            // Arrange
            var request = new RemoveCartItemRequest { ProductId = "PROD001" };

            _mockMediator
                .Setup(x => x.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ServiceResponse<bool> { IsSuccess = true, Data = true } as object);

            // Act
            var result = await _controller.RemoveProduct(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task ClearCart_Should_Return_OK_When_Valid()
        {
            // Arrange
            _mockMediator
                .Setup(x => x.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ServiceResponse<bool> { IsSuccess = true, Data = true } as object);

            // Act
            var result = await _controller.ClearCart();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }
    }
}
