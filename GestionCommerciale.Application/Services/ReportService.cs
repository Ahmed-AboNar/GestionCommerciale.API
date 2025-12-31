using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Application.Interfaces.Repositories;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Application.Services;

public interface IReportService
{
    Task<decimal> GetTotalSalesAsync();
    Task<decimal> GetTotalPurchasesAsync();
    Task<decimal> GetTotalProfitAsync();
    Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold);
}

public class ReportService : IReportService
{
    private readonly IGenericRepository<Sale> _saleRepository;
    private readonly IGenericRepository<Purchase> _purchaseRepository;
    private readonly IGenericRepository<Product> _productRepository;

    public ReportService(IGenericRepository<Sale> saleRepository, IGenericRepository<Purchase> purchaseRepository, IGenericRepository<Product> productRepository)
    {
        _saleRepository = saleRepository;
        _purchaseRepository = purchaseRepository;
        _productRepository = productRepository;
    }

    public async Task<decimal> GetTotalSalesAsync()
    {
        var sales = await _saleRepository.GetAllAsync();
        return sales.Sum(s => s.TotalAmount);
    }

    public async Task<decimal> GetTotalPurchasesAsync()
    {
        var purchases = await _purchaseRepository.GetAllAsync();
        return purchases.Sum(p => p.TotalAmount);
    }

    public async Task<decimal> GetTotalProfitAsync()
    {
        // Simple profit = Sales - Purchases (In a real system this involves COGS)
        var sales = await GetTotalSalesAsync();
        var purchases = await GetTotalPurchasesAsync();
        return sales - purchases;
    }

    public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold)
    {
        var products = await _productRepository.FindAsync(p => p.Quantity < threshold);
        // Mapping manually or using mapper if available
        return products.Select(p => new ProductDto 
        { 
            Id = p.Id, 
            Name = p.Name, 
            Code = p.Code, 
            Quantity = p.Quantity 
        });
    }
}
