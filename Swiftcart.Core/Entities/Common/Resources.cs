namespace SwiftCart.Core.Entities.Common
{
    public class Resources : IdsEntity
    {
        public string ResourceURL { get; set; }
        public bool IsImage { get; set; }
        protected Resources() { }
        public Resources(string url, bool isImage)
        {
            ResourceURL = url;
            IsImage = isImage;
        }
    }
}
