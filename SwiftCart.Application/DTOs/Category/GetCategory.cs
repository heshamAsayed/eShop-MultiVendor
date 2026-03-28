namespace SwiftCart.Application.DTOs.Category
{
    public record GetCategory(
        int Id,
        string Name, string Description, string ImageUrl
        );
}
