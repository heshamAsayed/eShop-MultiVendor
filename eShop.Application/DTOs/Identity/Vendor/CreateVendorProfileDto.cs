using System.ComponentModel.DataAnnotations;

namespace eShop.Application.DTOs.Identity.Vendor
{
    public class CreateVendorProfileDto
    {
        [Required]
        public string StoreName { get; set; } = string.Empty;
    }
}
