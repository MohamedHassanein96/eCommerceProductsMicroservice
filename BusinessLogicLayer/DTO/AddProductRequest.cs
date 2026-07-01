namespace BusinessLogicLayer.DTO;

public record AddProductRequest(string Name, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
{
    public AddProductRequest() : this(default, default, default, default)
    {
        
    }
}


