using System.ComponentModel.DataAnnotations;

namespace eShop.Application.DTOs.Orders
{
    public class CreateOrderItemDto
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
