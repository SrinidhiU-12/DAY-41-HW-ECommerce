
using ECommerce.Application.DTOs.Carts;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartDto> GetMyCartAsync(int userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);

        return cart == null ? new CartDto() : MapToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(
        int userId, int productId, int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException(
                "Quantity must be greater than zero.");

        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null || !product.IsActive)
            throw new InvalidOperationException(
                "Product is unavailable.");

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            cart = await _cartRepository.AddAsync(cart);
        }

        var existingItem = await _cartRepository
            .GetItemAsync(cart.CartId, productId);

        var newQuantity = (existingItem?.Quantity ?? 0) + quantity;

        if (newQuantity > (product.Inventory?.AvailableStock ?? 0))
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        if (existingItem != null)
        {
            existingItem.Quantity = newQuantity;
            await _cartRepository.UpdateItemAsync(existingItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = productId,
                Quantity = quantity,
                AddedAt = DateTime.UtcNow
            };

            await _cartRepository.AddItemAsync(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        return await GetMyCartAsync(userId);
    }

    public async Task<CartDto> UpdateItemAsync(
        int userId, int productId, int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException(
                "Quantity must be greater than zero.");

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart == null)
            throw new InvalidOperationException("Cart not found.");

        var item = cart.CartItems
            .FirstOrDefault(ci => ci.ProductId == productId);

        if (item == null)
            throw new InvalidOperationException(
                "Product not found in cart.");

        if (quantity > (item.Product.Inventory?.AvailableStock ?? 0))
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        item.Quantity = quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.UpdateItemAsync(item);
        await _cartRepository.SaveChangesAsync();

        return await GetMyCartAsync(userId);
    }

    public async Task<bool> RemoveItemAsync(int userId, int productId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart == null)
            return false;

        var removed = await _cartRepository
            .RemoveItemAsync(cart.CartId, productId);

        if (removed)
        {
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.SaveChangesAsync();
        }

        return removed;
    }

    private static CartDto MapToDto(Cart cart)
    {
        return new CartDto
        {
            CartId = cart.CartId,
            Items = cart.CartItems.Select(item => new CartItemDto
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                Description = item.Product.Description,
                ImageUrl = item.Product.ImageUrl,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                StockQuantity = item.Product.Inventory?.AvailableStock ?? 0
            }).ToList()
        };
    }
}
