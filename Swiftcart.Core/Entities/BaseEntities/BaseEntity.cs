namespace SwiftCart.Core.Entities.BaseEntities
{
    public abstract class BaseEntity : IdsEntity
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }


        public BaseEntity(string name) : base()
        {
            Name = name;
        }
        protected BaseEntity() : base() { }
    }
}