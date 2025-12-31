using GestionCommerciale.Domain.Common;

namespace GestionCommerciale.Domain.Entities;

public class StockMovement : BaseEntity
{
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
    public string Type { get; set; } = string.Empty; // "IN" (Entrée) or "OUT" (Sortie)
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;
    public string? ReferenceId { get; set; } // SaleId or PurchaseId
}
