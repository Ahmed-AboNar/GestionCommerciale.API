using GestionCommerciale.Domain.Common;

namespace GestionCommerciale.Domain.Entities;

public class SaleItem : BaseEntity
{
    public int SaleId { get; set; }
    public virtual Sale Sale { get; set; } = null!;
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
}
