using Microsoft.AspNetCore.Mvc;
using GestionCommerciale.Application.Services;
using Microsoft.AspNetCore.Authorization;
using GestionCommerciale.Application.Constants;

namespace GestionCommerciale.API.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize(Policy = Permissions.PurchasesRead)]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchasesController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpPost]
    [Authorize(Policy = Permissions.PurchasesCreate)]
    public async Task<IActionResult> CreatePurchase([FromBody] PurchaseDto purchaseDto)
    {
        try 
        {
            await _purchaseService.CreatePurchaseAsync(purchaseDto);
            return Ok(new { Message = "Achat enregistré avec succès" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
