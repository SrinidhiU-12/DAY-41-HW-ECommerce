
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface IInventoryRepository
{
    Task<List<Inventory>> GetAllAsync();

    Task<Inventory?> GetByProductIdAsync(int productId);

    Task SaveChangesAsync();
}
