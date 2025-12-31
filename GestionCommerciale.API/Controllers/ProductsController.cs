using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionCommerciale.Application.DTOs;
using GestionCommerciale.Application.Services;
using GestionCommerciale.Application.Constants;

namespace GestionCommerciale.API.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize(Policy = Permissions.ProductsRead)]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound(new { Message = "Produit non trouvé" });
        return Ok(product);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.ProductsCreate)]
    public async Task<IActionResult> CreateProduct(ProductDto productDto)
    {
        await _productService.AddProductAsync(productDto);
        return CreatedAtAction(nameof(GetProduct), new { id = productDto.Id }, productDto);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.ProductsUpdate)]
    public async Task<IActionResult> UpdateProduct(int id, ProductDto productDto)
    {
        if (id != productDto.Id) return BadRequest();
        await _productService.UpdateProductAsync(productDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.ProductsDelete)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _productService.DeleteProductAsync(id);
        return NoContent();
    }
}
