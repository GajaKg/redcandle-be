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
        private readonly IStockRepository _stockRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IStockRepository stockRepository,
            IUnitOfWork unitOfWork,
            ILogger<OrderService> logger)
        {
            _logger = logger;
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _stockRepository = stockRepository;
            _unitOfWork = unitOfWork;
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
            bool customerExists = await _customerRepository
                .CustomerExistsAsync(orderPostDto.CustomerId, cancellationToken);

            if (!customerExists)
            {
                return Result<OrderDto>.Failure(
                    ResultErrors.ValidationError(
                        $"Customer Id: {orderPostDto.CustomerId}. orderPostDto: {orderPostDto}"));
            }

            if (orderPostDto.OrderProducts.Count == 0)
            {
                return Result<OrderDto>.Failure(
                            ResultErrors.ValidationError(
                            $"Missing products: {orderPostDto.OrderProducts}"));
            }

            if (orderPostDto.OrderProducts.Any(p => p.Quantity <= 0))
            {
                ///@TODO      return Result<OrderDto>.Failure(ResultErrors.ValidationError("An order must contain at least one product."));
                return Result<OrderDto>.Failure(
                            ResultErrors.RecordNotFound(
                            $"Količina mora biti minimum 1"));
            }

            Order order = orderPostDto.ToOrderFromPostDto();

            foreach (var product in order.OrderProducts)
            {
                Entities.Stock? stock = await _stockRepository
                    .GetByProductIdWithTrackingAsync(product.ProductId, cancellationToken);

                if (stock is null)
                {
                    return Result<OrderDto>.Failure(
                        ResultErrors.RecordNotFound($"{product.ProductId}"));
                }

                if (stock.Quantity < product.Quantity)
                {
                    return Result<OrderDto>.Failure(
                        ResultErrors.ValidationError(
                            $"Nemate dovoljnu količinu u magacinu. {stock.ProductId}."));
                }

                stock.Quantity -= product.Quantity;
            }

            var createdOrder = await _orderRepository.CreateAsync(order, cancellationToken);

            if (createdOrder is null)
            {
                _logger.LogError($"Order");
                return Result<OrderDto>.Failure(ResultErrors.ServerError());
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            OrderDto? orderDto = await _orderRepository.GetByIdAsync(createdOrder.Id, cancellationToken);
            if (orderDto is null)
            {
                _logger.LogError($"Missing order.", [createdOrder.Id]);

                return Result<OrderDto>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {createdOrder.Id}"));
            }

            return Result<OrderDto>.Success(orderDto);
        }

        public async Task<Result<OrderDto?>> UpdateAsync(int id, OrderUpdateDto orderUpdateDto, CancellationToken cancellationToken)
        {
            var oldOrder = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (oldOrder is null)
            {
                return Result<OrderDto?>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {id}"));
            }

            var newOrder = orderUpdateDto.ToOrderFromUpdateOrderDto();

            var oldQuantities = oldOrder.OrderProducts
                .ToDictionary(p => p.ProductId, p => p.Quantity);

            var newQuantities = newOrder.OrderProducts
                .ToDictionary(p => p.ProductId, p => p.Quantity);

            var productIds = oldQuantities.Keys
                .Union(newQuantities.Keys)
                .ToList();

            // Validate all stock changes before modifying any stock.
            var stockChanges = new List<(Entities.Stock Stock, int Difference)>();

            foreach (var productId in productIds)
            {
                var oldQuantity = oldQuantities.GetValueOrDefault(productId);
                var newQuantity = newQuantities.GetValueOrDefault(productId);
                Console.WriteLine(oldQuantity);
                Console.WriteLine(newQuantity);
                Console.WriteLine(productId);
                Console.WriteLine("--------------------->");
                // Positive means more units are needed; negative means units are returned.
                var difference = newQuantity - oldQuantity;

                var stock = await _stockRepository.GetByProductIdWithTrackingAsync(productId, cancellationToken);

                if (stock is null)
                {
                    return Result<OrderDto?>.Failure(
                        ResultErrors.RecordNotFound($"Stock for Product Id: {productId}"));
                }

                if (difference > 0 && stock.Quantity < difference)
                {
                    return Result<OrderDto?>.Failure(
                        ResultErrors.ValidationError(
                            $"Insufficient stock for product {productId}."));
                }

                stockChanges.Add((stock, difference));
            }

            // Apply stock changes only after every product passes validation.
            foreach (var (stock, difference) in stockChanges)
            {
                stock.Quantity -= difference;
            }

            var updatedOrder = await _orderRepository.UpdateAsync(id, newOrder, cancellationToken);

            if (updatedOrder is null)
            {
                return Result<OrderDto?>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {id}"));
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updatedOrderDto = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (updatedOrderDto is null)
            {
                return Result<OrderDto?>.Failure(
                    ResultErrors.ServerError());
            }

            return Result<OrderDto?>.Success(updatedOrderDto);
            // Order orderModel = orderUpdateDto.ToOrderFromUpdateOrderDto();
            // OrderDto? oldOrder = await _orderRepository.GetByIdAsync(id, cancellationToken);

            // if (oldOrder is null)
            // {
            //     return Result<OrderDto?>.Failure(ResultErrors.RecordNotFound($" Order Id: {id} "));
            // }

            // Order? order = await _orderRepository.UpdateAsync(id, orderModel, cancellationToken);

            // // foreach (var product in order.OrderProducts)
            // for (int i = 0; i < order?.OrderProducts.Count; i++)
            // {
            //     var product = order.OrderProducts[i];
            //     var oldProduct = oldOrder.OrderProducts[i];

            //     Entities.Stock? stock = await _stockRepository
            //         .GetByProductIdWithTrackingAsync(product.ProductId, cancellationToken);

            //     if (stock is null)
            //     {
            //         return Result<OrderDto?>.Failure(
            //             ResultErrors.RecordNotFound($"{product.ProductId}"));
            //     }

            //     if (stock.Quantity < product.Quantity)
            //     {
            //         return Result<OrderDto?>.Failure(
            //             ResultErrors.ValidationError(
            //                 $"Insufficient stock for product {product.ProductId}."));
            //     }

            //     // add product order update, need to update dto
            //     var quantityDifference = product.Quantity - oldProduct.Quantity;
            //     stock.Quantity -= quantityDifference;
            //     // stock.Quantity -= product.Quantity;
            // }

            // await _unitOfWork.SaveChangesAsync(cancellationToken);

            // return Result<OrderDto?>.Success(order.ToOrderDto());
        }

        public async Task<Result<OrderDto>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            OrderDto? order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order is null)
            {
                return Result<OrderDto>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {id}"));
            }

            var deletedOrder = await _orderRepository.DeleteAsync(id, cancellationToken);

            if (deletedOrder is null)
            {
                return Result<OrderDto>.Failure(
                    ResultErrors.RecordNotFound($"Order Id: {id}"));
            }

            if (!deletedOrder.Delivered)
            {
                foreach (var orderProduct in deletedOrder.OrderProducts)
                {
                    Entities.Stock? stock = await _stockRepository.GetByProductIdWithTrackingAsync(orderProduct.ProductId, cancellationToken);

                    if (stock is null)
                    {
                        return Result<OrderDto>.Failure(
                            ResultErrors.RecordNotFound(
                                $"Stock for Product Id: {orderProduct.ProductId}"));
                    }

                    stock.Quantity += orderProduct.Quantity;
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<OrderDto>.Success(deletedOrder.ToOrderDto());
        }

    }
}