namespace BusinessLogicLayer.DTO;

public record UpdateProductRequest(string Name, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
{
    public UpdateProductRequest() :this( default, default, default, default)
    {
        
    }
}
