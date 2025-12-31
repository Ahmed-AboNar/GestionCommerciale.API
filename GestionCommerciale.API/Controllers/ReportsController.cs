using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionCommerciale.Application.Services;
using GestionCommerciale.Application.Constants;

namespace GestionCommerciale.API.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize(Policy = Permissions.ReportsView)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly IExcelService _excelService;
    private readonly IProductService _productService;

    public ReportsController(IReportService reportService, IExcelService excelService, IProductService productService)
    {
        _reportService = reportService;
        _excelService = excelService;
        _productService = productService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        return Ok(new
        {
            TotalSales = await _reportService.GetTotalSalesAsync(),
            TotalPurchases = await _reportService.GetTotalPurchasesAsync(),
            Profit = await _reportService.GetTotalProfitAsync()
        });
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 5)
    {
        return Ok(await _reportService.GetLowStockProductsAsync(threshold));
    }

    [HttpGet("export/products")]
    public async Task<IActionResult> ExportProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        var fileContent = _excelService.ExportToCsv(products);
        return File(fileContent, "text/csv", "products.csv");
    }
}
