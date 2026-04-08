using MarketCore.Application.DTOs;
using MarketCore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MarketCore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
    {
        throw new Exception();
        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("GetProduct{id}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpPost("CreateProduct")]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto createProductDto)
    {
        var product = await _productService.CreateProductAsync(createProductDto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("UpdateProduct{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto updateProductDto)
    {
        if (id != updateProductDto.Id) return BadRequest("ID mismatch");

        try
        {
            await _productService.UpdateProductAsync(updateProductDto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("DeleteProduct{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _productService.DeleteProductAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
