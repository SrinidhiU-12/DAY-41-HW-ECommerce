//using ECommerce.Domain.Entities;

//namespace ECommerce.Application.Interfaces.Repositories;

//public interface IProductRepository
//{
//    Task<List<Product>> GetAllAsync();

//    Task<Product?> GetByIdAsync(int id);

//    Task AddAsync(Product product);

//    void Update(Product product);

//    void Delete(Product product);

//    Task SaveChangesAsync();
//}     


using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);

    Task SaveChangesAsync();

    Task<(List<Product> Products, int TotalCount)> GetFilteredAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy,
        int pageNumber,
        int pageSize);
}
