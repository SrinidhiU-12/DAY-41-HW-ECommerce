//using ECommerce.Application.DTOs.Products;
//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Application.Interfaces.Services;
//using ECommerce.Domain.Entities;

//namespace ECommerce.Application.Services;

//public class ProductService : IProductService
//{
//    private readonly IProductRepository _productRepository;
//    private readonly ICategoryRepository _categoryRepository;

//    public ProductService(
//        IProductRepository productRepository,
//        ICategoryRepository categoryRepository)
//    {
//        _productRepository = productRepository;
//        _categoryRepository = categoryRepository;
//    }

//    public async Task<List<ProductDto>> GetAllAsync()
//    {
//        var products = await _productRepository.GetAllAsync();

//        return products.Select(p => new ProductDto
//        {
//            ProductId = p.ProductId,
//            ProductName = p.ProductName,
//            Description = p.Description,
//            ImageUrl = p.ImageUrl,
//            Price = p.Price,
//            CategoryId = p.CategoryId,
//            CategoryName = p.Category.CategoryName,
//            IsActive = p.IsActive
//        }).ToList();
//    }

//    public async Task<ProductDto?> GetByIdAsync(int id)
//    {
//        var product = await _productRepository.GetByIdAsync(id);

//        if (product == null)
//            return null;

//        return MapToDto(product);
//    }

//    public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
//    {
//        if (dto.Price <= 0)
//            throw new ArgumentException("Product price must be greater than zero.");

//        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

//        if (category == null)
//            throw new KeyNotFoundException("Selected category does not exist.");

//        var product = new Product
//        {
//            ProductName = dto.ProductName.Trim(),
//            Description = dto.Description.Trim(),
//            ImageUrl = dto.ImageUrl,
//            Price = dto.Price,
//            CategoryId = dto.CategoryId,
//            IsActive = true
//        };

//        await _productRepository.AddAsync(product);
//        await _productRepository.SaveChangesAsync();

//        return new ProductDto
//        {
//            ProductId = product.ProductId,
//            ProductName = product.ProductName,
//            Description = product.Description,
//            ImageUrl = product.ImageUrl,
//            Price = product.Price,
//            CategoryId = product.CategoryId,
//            CategoryName = category.CategoryName,
//            IsActive = product.IsActive
//        };
//    }

//    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
//    {
//        var product = await _productRepository.GetByIdAsync(id);

//        if (product == null)
//            return null;

//        if (dto.Price <= 0)
//            throw new ArgumentException("Product price must be greater than zero.");

//        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

//        if (category == null)
//            throw new KeyNotFoundException("Selected category does not exist.");

//        product.ProductName = dto.ProductName.Trim();
//        product.Description = dto.Description.Trim();
//        product.ImageUrl = dto.ImageUrl;
//        product.Price = dto.Price;
//        product.CategoryId = dto.CategoryId;
//        product.IsActive = dto.IsActive;

//        _productRepository.Update(product);
//        await _productRepository.SaveChangesAsync();

//        return MapToDto(product);
//    }

//    public async Task<bool> DeleteAsync(int id)
//    {
//        var product = await _productRepository.GetByIdAsync(id);

//        if (product == null)
//            return false;

//        _productRepository.Delete(product);
//        await _productRepository.SaveChangesAsync();

//        return true;
//    }

//    private static ProductDto MapToDto(Product product)
//    {
//        return new ProductDto
//        {
//            ProductId = product.ProductId,
//            ProductName = product.ProductName,
//            Description = product.Description,
//            ImageUrl = product.ImageUrl,

//            Price = product.Price,
//            CategoryId = product.CategoryId,
//            CategoryName = product.Category.CategoryName,
//            IsActive = product.IsActive
//        };
//    }
//} 


using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(p => new ProductDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Description = p.Description,
            ImageUrl = p.ImageUrl,
            Price = p.Price,
            CategoryId = p.CategoryId,
            CategoryName = p.Category.CategoryName,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt
        }).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return null;

        return MapToDto(product);
    }

    public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
    {
        if (dto.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Selected category does not exist.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description.Trim(),
            ImageUrl = dto.ImageUrl,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            IsActive = true,
            Inventory = new Inventory
            {
                AvailableStock = 0,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = category.CategoryName,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return null;

        if (dto.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Selected category does not exist.");

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description.Trim();
        product.ImageUrl = dto.ImageUrl;
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    public async Task<ProductCatalogDto> GetCatalogAsync(
    string? search,
    int? categoryId,
    decimal? minPrice,
    decimal? maxPrice,
    string? sortBy,
    int pageNumber,
    int pageSize)
    {
        if (minPrice.HasValue && maxPrice.HasValue &&
            minPrice.Value > maxPrice.Value)
        {
            throw new ArgumentException(
                "Minimum price cannot be greater than maximum price.");
        }

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (products, totalCount) =
            await _productRepository.GetFilteredAsync(
                search,
                categoryId,
                minPrice,
                maxPrice,
                sortBy,
                pageNumber,
                pageSize);

        return new ProductCatalogDto
        {
            Items = products.Select(MapToDto).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };
    }
}
