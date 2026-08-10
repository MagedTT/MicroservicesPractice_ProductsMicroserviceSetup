namespace DataAccessLayer.Exceptions;

public sealed class ProductNotFoundException : NotFoundException
{
    public ProductNotFoundException(string message)
        : base(message)
    { }
}