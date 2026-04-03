using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Identity
{
    public class GetUserModel
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsVendor { get; set; }

        public string? VendorStoreName { get; set; }
    }
}
