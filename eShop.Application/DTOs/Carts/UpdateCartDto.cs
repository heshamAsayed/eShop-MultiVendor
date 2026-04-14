using System.ComponentModel.DataAnnotations;

namespace eShop.Application.DTOs.Carts
{
    public class UpdateCartDto
    {
        [Required]
        public string CartId { get; set; } = string.Empty;

        [Required]
        public List<CreateCartItemDto> Items { get; set; } = new();
    }
}
