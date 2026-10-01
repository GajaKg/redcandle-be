using API.Dtos.Order;
using API.Entities;
using API.Infrastructure.ErrorHandling;
using API.Interfaces;
using API.Mappers;

namespace API.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;

        public OrderService(IOrderRepository orderRepository, ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
        }

        public async Task<Result<List<OrderDto>>> GetAllAsync(CancellationToken cancellationToken)
        {
            List<OrderDto> orders = await _orderRepository.GetAllAsync(cancellationToken);
            return Result<List<OrderDto>>.Success(orders);
        }

        public async Task<Result<OrderDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            OrderDto? orderDto = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (orderDto is null)
            {
                return Result<OrderDto>.Failure(ResultErrors.RecordNotFound($" Order Id: {id} "));
            }

            return Result<OrderDto>.Success(orderDto);
        }

        public async Task<Result<List<OrderDto>>> GetOrdersByClientIdAsync(int id, CancellationToken cancellationToken)
        {
            List<OrderDto> orders = await _orderRepository.GetOrdersByClientIdAsync(id, cancellationToken);
            return Result<List<OrderDto>>.Success(orders);
        }

        public async Task<Result<OrderDto>> CreateAsync(OrderPostDto orderPostDto, CancellationToken cancellationToken)
        {
            var customerExists = await _customerRepository.CustomerExistsAsync(orderPostDto.CustomerId, cancellationToken);

            if (!customerExists)
            {
                return Result<OrderDto>.Failure(
                    ResultErrors.RecordNotFound(
                        $"Customer Id: {orderPostDto.CustomerId}"));
            }

            if (orderPostDto.OrderProducts.Count == 0)
            {
                return Result<OrderDto>.Failure(
                            ResultErrors.RecordNotFound(
                            $"Missing products: {orderPostDto.OrderProducts}"));
            }

            if (orderPostDto.OrderProducts.Any(p => p.Quantity <= 0))
            {
                ///@TODO      return Result<OrderDto>.Failure(ResultErrors.ValidationError("An order must contain at least one product."));
                return Result<OrderDto>.Failure(
                            ResultErrors.RecordNotFound(
                            $"Products qunatity less then 1"));
            }

            var order = orderPostDto.ToOrderFromPostDto();

            var createdOrder = await _orderRepository.CreateAsync(order, cancellationToken);

            if (createdOrder is null)
            {
                return Result<OrderDto>.Failure(ResultErrors.ServerError());
            }

            var orderDto = await _orderRepository.GetByIdAsync(createdOrder.Id, cancellationToken);
            if (orderDto is null)
            {
                return Result<OrderDto>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {createdOrder.Id}"));
            }

            return Result<OrderDto>.Success(orderDto);
            // return Result<OrderDto>.Success(createdOrder!.ToOrderDto());
            // Order orderEntity = orderPostDto.ToOrderFromPostOrderDto();
            // Order? order = await _orderRepository.CreateAsync(orderEntity, cancellationToken);

            // return order is not null ?
            //     Result<OrderDto>.Success(order.ToOrderDto()) :
            //     Result<OrderDto>.Failure(ResultErrors.ServerError());
        }

        public async Task<Result<OrderDto?>> UpdateAsync(int id, OrderUpdateDto orderUpdateDto, CancellationToken cancellationToken)
        {
            Order orderModel = orderUpdateDto.ToOrderFromUpdateOrderDto();
            Order? order = await _orderRepository.UpdateAsync(id, orderModel, cancellationToken);

            if (order is null)
            {
                return Result<OrderDto?>.Failure(ResultErrors.RecordNotFound($" Order Id: {id} "));
            }

            return Result<OrderDto?>.Success(order.ToOrderDto());
        }

        public async Task<Result<OrderDto>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.DeleteAsync(id, cancellationToken);

            if (order is null)
            {
                return Result<OrderDto>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {id}"));
            }

            return Result<OrderDto>.Success(order.ToOrderDto());
        }

    }
}