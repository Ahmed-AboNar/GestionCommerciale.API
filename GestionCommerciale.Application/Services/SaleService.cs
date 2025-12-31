using AutoMapper;
using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Application.Interfaces;
using GestionCommerciale.Application.Interfaces.Repositories;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Application.Services;

public interface ISaleService
{
    Task CreateSaleAsync(SaleDto saleDto);
}

public class SaleService : ISaleService
{
    private readonly IGenericRepository<Sale> _saleRepository;
    private readonly IStockService _stockService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SaleService(IGenericRepository<Sale> saleRepository, IStockService stockService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _stockService = stockService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task CreateSaleAsync(SaleDto saleDto)
    {
        var sale = _mapper.Map<Sale>(saleDto);
        sale.SaleDate = DateTime.UtcNow;

        foreach (var item in saleDto.SaleItems)
        {
            await _stockService.UpdateStockAsync(item.ProductId, item.Quantity, "OUT", null);
        }

        await _saleRepository.AddAsync(sale);
        await _unitOfWork.CompleteAsync();
    }
}

public class SaleDto
{
    public int CustomerId { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public List<SaleItemDto> SaleItems { get; set; } = new();
}

public class SaleItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
