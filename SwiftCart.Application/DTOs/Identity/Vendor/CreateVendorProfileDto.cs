using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Identity.Vendor
{
    public class CreateVendorProfileDto
    {
        [Required]
        public string StoreName { get; set; } = string.Empty;
    }
}
