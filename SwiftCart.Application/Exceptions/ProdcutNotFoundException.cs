namespace SwiftCart.Application.Exceptions
{
    public class ProdcutNotFoundException : Exception
    {
        public ProdcutNotFoundException(string message) : base(message) { }
    }
}
