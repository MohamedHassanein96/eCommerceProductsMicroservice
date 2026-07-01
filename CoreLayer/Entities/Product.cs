namespace CoreLayer.Entities;

public class Product
{
    public  Guid ID { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double? UnitPrice { get; set; }
    public int? QuantityInStock { get; set; }
}
