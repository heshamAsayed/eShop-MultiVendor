using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Carts
{
    public class GetCartDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public List<GetCartItemDto> Items { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}
