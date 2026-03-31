using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Orders
{
    public class CreateOrderDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
