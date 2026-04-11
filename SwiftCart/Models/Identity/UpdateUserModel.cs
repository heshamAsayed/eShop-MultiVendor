using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Models.Identity
{
    public class UpdateUserModel
    {
        [StringLength(100)]
        public string? FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public bool HasVendorProfile { get; set; }
        public bool VendorIsApproved { get; set; }
        public bool VendorIsRejected { get; set; }
        public bool IsVendor { get; set; }
    }
}
