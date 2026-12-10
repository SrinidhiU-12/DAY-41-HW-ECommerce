
namespace ECommerce.Application.DTOs.Products;

public class ProductCatalogDto
{
    public List<ProductDto> Items { get; set; } = new();

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling((double)TotalCount / PageSize);
}
