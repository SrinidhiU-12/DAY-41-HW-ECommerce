using ECommerce.Application.DTOs.Products;

namespace ECommerce.Application.Interfaces.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();

    Task<ProductCatalogDto> GetCatalogAsync(
    string? search,
    int? categoryId,
    decimal? minPrice,
    decimal? maxPrice,
    string? sortBy,
    int pageNumber,
    int pageSize);

    Task<ProductDto?> GetByIdAsync(int id);

    Task<ProductDto?> CreateAsync(CreateProductDto dto);

    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto);

    Task<bool> DeleteAsync(int id);
}