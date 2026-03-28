using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Products
{
    public class Specifications : IdsEntity
    {
        public string? CPU { get; set; }
        public string? RAM { get; set; }
        public string? Storage { get; set; }
        public string? Display { get; set; }
        public string? Battery { get; set; }
        public string? OperatingSystem { get; set; }
    }
}