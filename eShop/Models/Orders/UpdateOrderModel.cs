using System.ComponentModel.DataAnnotations;

namespace eShop.Models.Orders
{
    public class UpdateOrderModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty;

        public bool? IsPaid { get; set; }
    }
}
