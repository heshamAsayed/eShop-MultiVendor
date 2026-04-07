namespace SwiftCart.Core.Entities.Common
{
    public abstract class IdsEntity
    {
        public string Id { get; set; }

        public IdsEntity()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}