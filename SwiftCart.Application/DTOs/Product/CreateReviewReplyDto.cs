using System.ComponentModel.DataAnnotations;

namespace SwiftCart.Application.DTOs.Product
{
    public class CreateReviewReplyDto
    {
        [Required]
        public string Comment { get; set; } = string.Empty;
    }
}
