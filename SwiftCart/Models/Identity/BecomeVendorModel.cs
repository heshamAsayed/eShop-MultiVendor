using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Identity
{
    public class BecomeVendorModel
    {
        [Required(ErrorMessage = "Store name is required")]
        [MaxLength(100, ErrorMessage = "Store name cannot exceed 100 characters")]
        public string StoreName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format")]
        [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }

        [MaxLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
        public string? Location { get; set; }

        [Display(Name = "Accept terms")]
        public bool AcceptTerms { get; set; }
    }
}
