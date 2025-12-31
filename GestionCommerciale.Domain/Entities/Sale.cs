using GestionCommerciale.Domain.Common;

namespace GestionCommerciale.Domain.Entities;

public class Sale : BaseEntity
{
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; } = null!;
    public string UserId { get; set; } = string.Empty; // From Identity
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
