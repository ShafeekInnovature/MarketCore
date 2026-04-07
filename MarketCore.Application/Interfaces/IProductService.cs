using MarketCore.Application.DTOs;
using MarketCore.Core.Entities;

namespace MarketCore.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto productDto);
    Task UpdateProductAsync(UpdateProductDto productDto);
    Task DeleteProductAsync(int id);
}