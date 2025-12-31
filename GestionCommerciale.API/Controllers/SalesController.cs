using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionCommerciale.Application.Services;
using GestionCommerciale.Application.Constants;

namespace GestionCommerciale.API.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize(Policy = Permissions.SalesRead)]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpPost]
    [Authorize(Policy = Permissions.SalesCreate)]
    public async Task<IActionResult> CreateSale([FromBody] SaleDto saleDto)
    {
        try 
        {
            await _saleService.CreateSaleAsync(saleDto);
            return Ok(new { Message = "Vente enregistrée avec succès" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
