using API.Dtos.Order;
using API.Entities;
using API.Infrastructure.ErrorHandling;

namespace API.Services.OrderService
{
    public interface IOrderService
    {
        Task<Result<List<OrderDto>>> GetAllAsync(CancellationToken cancellationToken);
        Task<Result<OrderDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Result<List<OrderDto>>> GetOrdersByClientIdAsync(int id, CancellationToken cancellationToken);
        Task<Result<OrderDto>> CreateAsync(OrderPostDto orderPostDto, CancellationToken cancellationToken);
        Task<Result<OrderDto?>> UpdateAsync(int id, OrderUpdateDto orderUpdateDto, CancellationToken cancellationToken);
        Task<Result<OrderDto>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}