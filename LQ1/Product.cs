using System.Runtime.CompilerServices;

namespace LQ1;

public class Product
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? Category { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }

    public ProductDTO ToDto()
    {
        return new ProductDTO(this.Name, this.Category, this.UnitPrice);
    }
    public override string ToString()
        => $"Id:{Id}, Name:{Name}, Category:{Category}, UnitPrice:{UnitPrice}, UnitsInStock:{UnitsInStock}";


}
