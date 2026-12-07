
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(new[]
            {
                new
                {
                    Id = 1,
                    Name = "Wireless Headphones",
                    Price = 2499,
                    Category = "Audio & Technology",
                    Description = "Enjoy immersive sound and comfortable listening.",
ImageUrl = "https://images.unsplash.com/photo-1505740106531-4243f3831c78?auto=format&fit=crop&w=900&q=85"
                },
                new
                {
                    Id = 2,
                    Name = "Smart Watch",
                    Price = 3299,
                    Category = "Wearable Technology",
                    Description = "Stay connected and track your everyday activities.",
ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85"
                }
            });
        }
    }
}
