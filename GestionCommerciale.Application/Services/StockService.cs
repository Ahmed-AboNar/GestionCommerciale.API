using GestionCommerciale.Application.Interfaces;
using GestionCommerciale.Application.Interfaces.Repositories;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Application.Services;

public interface IStockService
{
    Task UpdateStockAsync(int productId, int quantity, string type, string? referenceId);
}

public class StockService : IStockService
{
    private readonly IGenericRepository<Product> _productRepository;
    private readonly IGenericRepository<StockMovement> _movementRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockService(IGenericRepository<Product> productRepository, IGenericRepository<StockMovement> movementRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _movementRepository = movementRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task UpdateStockAsync(int productId, int quantity, string type, string? referenceId)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null) throw new Exception("Produit non trouvé.");

        if (type == "OUT" && product.Quantity < quantity)
        {
            throw new Exception("Quantité en stock insuffisante.");
        }

        if (type == "IN")
            product.Quantity += quantity;
        else
            product.Quantity -= quantity;

        var movement = new StockMovement
        {
            ProductId = productId,
            Quantity = quantity,
            Type = type,
            ReferenceId = referenceId,
            MovementDate = DateTime.UtcNow
        };

        await _movementRepository.AddAsync(movement);
        _productRepository.Update(product);
        await _unitOfWork.CompleteAsync();
    }
}
