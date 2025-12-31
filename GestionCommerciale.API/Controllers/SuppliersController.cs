using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Application.Services;
using GestionCommerciale.Application.Constants;

namespace GestionCommerciale.API.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize(Policy = Permissions.UsersManage)]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SupplierDto>>> GetSuppliers()
    {
        var suppliers = await _supplierService.GetAllSuppliersAsync();
        return Ok(suppliers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SupplierDto>> GetSupplier(int id)
    {
        var supplier = await _supplierService.GetSupplierByIdAsync(id);
        if (supplier == null) return NotFound(new { Message = "Fournisseur non trouvé" });
        return Ok(supplier);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSupplier(SupplierDto supplierDto)
    {
        await _supplierService.AddSupplierAsync(supplierDto);
        return CreatedAtAction(nameof(GetSupplier), new { id = supplierDto.Id }, supplierDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSupplier(int id, SupplierDto supplierDto)
    {
        if (id != supplierDto.Id) return BadRequest();
        await _supplierService.UpdateSupplierAsync(supplierDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSupplier(int id)
    {
        await _supplierService.DeleteSupplierAsync(id);
        return NoContent();
    }
}
