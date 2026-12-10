
//using Microsoft.AspNetCore.Mvc;

//namespace ECommerce.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ProductsController : ControllerBase
//    {
//        [HttpGet]
//        public IActionResult GetProducts()
//        {
//            return Ok(new[]
//            {
//                new
//                {
//                    Id = 1,
//                    Name = "Wireless Headphones",
//                    Price = 2499,
//                    Category = "Audio & Technology",
//                    Description = "Enjoy immersive sound and comfortable listening.",
//                    ImageUrl = "https://images.unsplash.com/photo-1505740106531-4243f3831c78?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 2,
//                    Name = "Smart Watch",
//                    Price = 3299,
//                    Category = "Wearable Technology",
//                    Description = "Stay connected and track your everyday activities.",
//                    ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 3,
//                    Name = "Running Sneakers",
//                    Price = 1899,
//                    Category = "Fashion & Footwear",
//                    Description = "Comfortable sneakers for your everyday adventures.",
//                    ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 4,
//                    Name = "Travel Backpack",
//                    Price = 1499,
//                    Category = "Bags & Accessories",
//                    Description = "A practical backpack for work, travel and daily use.",
//                    ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 5,
//                    Name = "Classic Sunglasses",
//                    Price = 999,
//                    Category = "Fashion & Accessories",
//                    Description = "Complete your look with a timeless style.",
//                    ImageUrl = "https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 6,
//                    Name = "Digital Camera",
//                    Price = 12499,
//                    Category = "Electronics",
//                    Description = "Capture your favourite moments in detail.",
//                    ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 7,
//                    Name = "Minimalist Desk Lamp",
//                    Price = 1799,
//                    Category = "Home & Living",
//                    Description = "Brighten your workspace with a modern desk lamp.",
//                    ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 8,
//                    Name = "Premium Coffee Mug",
//                    Price = 599,
//                    Category = "Home & Kitchen",
//                    Description = "Enjoy your favourite beverages in style.",
//                    ImageUrl = "https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 9,
//                    Name = "Laptop",
//                    Price = 45999,
//                    Category = "Electronics",
//                    Description = "A reliable laptop for work, study and entertainment.",
//                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=85"
//                },
//                new
//                {
//                    Id = 10,
//                    Name = "Coffee Maker",
//                    Price = 2499,
//                    Category = "Home Appliances",
//                    Description = "Brew your favourite coffee at home with ease.",
//                    ImageUrl = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=900&q=85"
//                }
//            });
//        }
//    }
//}
using Microsoft.AspNetCore.Authorization;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();
        return Ok(products);
    }


    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog(
    [FromQuery] string? search,
    [FromQuery] int? categoryId,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    [FromQuery] string? sortBy,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        try
        {
            var catalog = await _productService.GetCatalogAsync(
                search,
                categoryId,
                minPrice,
                maxPrice,
                sortBy,
                pageNumber,
                pageSize);

            return Ok(catalog);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        try
        {
            var product = await _productService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product!.ProductId },
                product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductDto dto)
    {
        try
        {
            var product = await _productService.UpdateAsync(id, dto);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            return Ok(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Product not found." });

        return NoContent();
    }
}
