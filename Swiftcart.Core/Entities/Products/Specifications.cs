using SwiftCart.Core.Entities.BaseEntities;
namespace SwiftCart.Core.Entities.Products
{
    public class Specifications : IdsEntity
    {
        public string? CPU { get; private set; }
        public string? RAM { get; private set; }
        public string? Storage { get; private set; }
        public string? Display { get; private set; }
        public string? Battery { get; private set; }
        public string? OperatingSystem { get; private set; }

        protected Specifications() { }

        public void SetSpecs(string? cpu, string? ram, string? storage, string? display, string? battery, string? os)
        {
            CPU = cpu;
            RAM = ram;
            Storage = storage;
            Display = display;
            Battery = battery;
            OperatingSystem = os;
        }
    }
}