using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleItem> SaleItems { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseItem> PurchaseItems { get; set; }
    public DbSet<StockMovement> StockMovements { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Fluent API configurations if needed
        builder.Entity<Product>()
            .Property(p => p.PurchasePrice)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .Property(p => p.SalePrice)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(s => s.TaxAmount)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(s => s.DiscountAmount)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(s => s.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<SaleItem>()
            .Property(si => si.UnitPrice)
            .HasPrecision(18, 2);

        builder.Entity<SaleItem>()
            .Property(si => si.Total)
            .HasPrecision(18, 2);

        builder.Entity<Purchase>()
            .Property(p => p.TaxAmount)
            .HasPrecision(18, 2);

        builder.Entity<Purchase>()
            .Property(p => p.DiscountAmount)
            .HasPrecision(18, 2);

        builder.Entity<Purchase>()
            .Property(p => p.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<PurchaseItem>()
            .Property(pi => pi.UnitPrice)
            .HasPrecision(18, 2);

        builder.Entity<PurchaseItem>()
            .Property(pi => pi.Total)
            .HasPrecision(18, 2);

        builder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId);
    }
}
