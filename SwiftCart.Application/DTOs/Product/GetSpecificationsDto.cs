namespace SwiftCart.Application.DTOs.Product
{
    public class GetSpecificationsDto
    {
        public string Id { get; set; } = string.Empty;
        /// <summary>Generic key when specifications are stored as key/value rows.</summary>
        public string? SpecKey { get; set; }
        public string? SpecValue { get; set; }
        public string? CPU { get; set; }
        public string? RAM { get; set; }
        public string? Storage { get; set; }
        public string? Display { get; set; }
        public string? Battery { get; set; }
        public string? OperatingSystem { get; set; }
    }
}
