namespace SwiftCart.Application.Exceptions
{
    public class CartItemException : Exception
    {
        public CartItemException(string meassage) : base(meassage) { }
    }
}
