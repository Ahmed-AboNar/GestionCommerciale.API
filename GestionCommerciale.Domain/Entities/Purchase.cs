using GestionCommerciale.Domain.Common;

namespace GestionCommerciale.Domain.Entities;

public class Purchase : BaseEntity
{
    public int SupplierId { get; set; }
    public virtual Supplier Supplier { get; set; } = null!;
    public string UserId { get; set; } = string.Empty; // From Identity
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public virtual ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
}
