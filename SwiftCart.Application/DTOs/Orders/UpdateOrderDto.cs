using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Orders
{
    public class UpdateOrderDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty;

        public bool? IsPaid { get; set; }
    }
}
