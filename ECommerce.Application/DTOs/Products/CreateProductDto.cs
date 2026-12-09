//using System.ComponentModel.DataAnnotations;

//namespace ECommerce.Application.DTOs.Products;

//public class CreateProductDto
//{
//    [Required]
//    [StringLength(150)]
//    public string ProductName { get; set; } = string.Empty;

//    [Required]
//    [StringLength(500)]
//    public string Description { get; set; } = string.Empty;

//    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
//    public decimal Price { get; set; }

//    [Range(1, int.MaxValue)]
//    public int CategoryId { get; set; }
//} 

using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Products;

public class CreateProductDto
{
    [Required]
    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    [Url]
    public string? ImageUrl { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}