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
    }
}
