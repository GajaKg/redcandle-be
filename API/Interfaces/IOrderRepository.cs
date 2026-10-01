using API.Dtos.Order;
using API.Entities;

namespace API.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<OrderDto>> GetOrdersByClientIdAsync(int id, CancellationToken cancellationToken);
        Task<Order?> CreateAsync(Order customerOrder, CancellationToken cancellationToken);
        Task<Order?> UpdateAsync(int id, Order customerOrder, CancellationToken cancellationToken);
        Task<Order?> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<bool> OrderExistsAsync(int id, CancellationToken cancellationToken);
    }
}