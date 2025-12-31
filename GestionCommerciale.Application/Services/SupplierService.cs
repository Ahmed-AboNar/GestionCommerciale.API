using AutoMapper;
using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Application.Interfaces;
using GestionCommerciale.Application.Interfaces.Repositories;
using GestionCommerciale.Domain.Entities;

namespace GestionCommerciale.Application.Services;

public interface ISupplierService
{
    Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync();
    Task<SupplierDto?> GetSupplierByIdAsync(int id);
    Task AddSupplierAsync(SupplierDto supplierDto);
    Task UpdateSupplierAsync(SupplierDto supplierDto);
    Task DeleteSupplierAsync(int id);
}

public class SupplierService : ISupplierService
{
    private readonly IGenericRepository<Supplier> _supplierRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SupplierService(IGenericRepository<Supplier> supplierRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _supplierRepository = supplierRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync()
    {
        var suppliers = await _supplierRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<SupplierDto>>(suppliers);
    }

    public async Task<SupplierDto?> GetSupplierByIdAsync(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        return _mapper.Map<SupplierDto>(supplier);
    }

    public async Task AddSupplierAsync(SupplierDto supplierDto)
    {
        var supplier = _mapper.Map<Supplier>(supplierDto);
        await _supplierRepository.AddAsync(supplier);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateSupplierAsync(SupplierDto supplierDto)
    {
        var supplier = _mapper.Map<Supplier>(supplierDto);
        _supplierRepository.Update(supplier);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteSupplierAsync(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier != null)
        {
            _supplierRepository.Delete(supplier);
            await _unitOfWork.CompleteAsync();
        }
    }
}
