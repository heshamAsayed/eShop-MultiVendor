namespace SwiftCart.Core.Entities.BaseEntities
{
    public abstract class IdsEntity
    {
        public string Id { get; protected set; }

        public IdsEntity()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}