using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    public class UpdateSpecificationsDto
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        public string? SpecKey { get; set; }
        public string? SpecValue { get; set; }
    }
}
