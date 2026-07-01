namespace BusinessLogicLayer.DTO;

public record ProductResponse(Guid ID, string Name, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
{
    public ProductResponse() : this(default, default, default, default, default)
    {
    }
}