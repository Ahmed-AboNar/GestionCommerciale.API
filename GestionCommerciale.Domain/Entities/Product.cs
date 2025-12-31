using GestionCommerciale.Domain.Common;

namespace GestionCommerciale.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public int Quantity { get; set; }
    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;
}
