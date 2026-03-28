namespace SwiftCart.Infrastructure.Excpetions
{
    public class DbErrorException : Exception
    {
        public DbErrorException(string message) : base(message) { }
    }
}
