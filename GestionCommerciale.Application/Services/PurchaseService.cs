using AutoMapper;
using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Application.Interfaces;
using GestionCommerciale.Application.Interfaces.Repositories;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Application.Services;

public interface IPurchaseService
{
    Task CreatePurchaseAsync(PurchaseDto purchaseDto);
}

public class PurchaseService : IPurchaseService
{
    private readonly IGenericRepository<Purchase> _purchaseRepository;
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PurchaseService(IGenericRepository<Purchase> purchaseRepository, IStockService stockService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _purchaseRepository = purchaseRepository;
        _stockService = stockService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task CreatePurchaseAsync(PurchaseDto purchaseDto)
    {
        var purchase = _mapper.Map<Purchase>(purchaseDto);
        purchase.PurchaseDate = DateTime.UtcNow;

        foreach (var item in purchaseDto.PurchaseItems)
        {
            await _stockService.UpdateStockAsync(item.ProductId, item.Quantity, "IN", null);
        }

        await _purchaseRepository.AddAsync(purchase);
        await _unitOfWork.CompleteAsync();
    }
}

public class PurchaseDto
{
    public int SupplierId { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PurchaseItemDto> PurchaseItems { get; set; } = new();
}

public class PurchaseItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
