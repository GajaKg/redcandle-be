using System.Linq.Expressions;
using API.Dtos.Order;
using API.Entities;

namespace API.Mappers
{
    public static class OrderMapper
    {
        public static OrderDto ToOrderDto(this Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                Date = order.Date,
                DateDelivery = order.DateDelivery,
                Paid = order.Paid,
                Delivered = order.Delivered,
                Note = order.Note,
                OrderProducts = order.OrderProducts
                    .Select(op => new OrderProductDto
                    {
                        Id = op.Id,
                        ProductId = op.ProductId,
                        Name = op.Product.Name,
                        Quantity = op.Quantity
                    })
                    .ToList()
            };
        }

        //intended for EF Core projection.
        public static Expression<Func<Order, OrderDto>> ToOrderDtoV2 =
        order => new OrderDto
        {
            Id = order.Id,
            Date = order.Date,
            DateDelivery = order.DateDelivery,
            Paid = order.Paid,
            Delivered = order.Delivered,
            Note = order.Note,
            OrderProducts = order.OrderProducts
                            .Select(op => new OrderProductDto
                            {
                                Id = op.Id,
                                ProductId = op.ProductId,
                                Name = op.Product.Name,
                                Quantity = op.Quantity
                            })
                            .ToList()
        };

        // public static Order ToOrderFromPostOrderDto(this OrderPostDto orderPostDto, int customerId)
        public static Order ToOrderFromPostOrderDto(this OrderPostDto orderPostDto)
        {
            return new Order
            {
                CustomerId = orderPostDto.CustomerId,
                Paid = orderPostDto.Paid,
                // Date = orderPostDto.Date.UtcDateTime,
                Delivered = orderPostDto.Delivered,
                DateDelivery = orderPostDto.DateDelivery,
                Note = orderPostDto.Note,
                // OrderProducts = orderPostDto.Products.Select(p => p.FromProductPostDtoToProduct()).ToList()
                OrderProducts = orderPostDto.OrderProducts.Select(p => new OrderProduct
                {
                    Quantity = p.Quantity,
                    ProductId = p.ProductId,
                }).ToList()
            };
        }

        public static Order ToOrderFromUpdateOrderDto(this OrderUpdateDto orderUpdateDto)
        {
            return new Order
            {
                Paid = orderUpdateDto.Paid,
                Date = orderUpdateDto.Date,
                Delivered = orderUpdateDto.Delivered,
                Note = orderUpdateDto.Note,
                DateDelivery = orderUpdateDto.DateDelivery,
                OrderProducts = orderUpdateDto.OrderProducts
                    .Select(p => new OrderProduct
                    {
                        ProductId = p.ProductId,
                        Quantity = p.Quantity
                    })
                    .ToList()
            };
        }

        public static Order ToOrderFromPostDto(this OrderPostDto dto)
        {
            return new Order
            {
                CustomerId = dto.CustomerId,
                // Date = dto.Date.UtcDateTime,
                DateDelivery = dto.DateDelivery,
                Delivered = dto.Delivered,
                Paid = dto.Paid,
                Note = dto.Note,

                OrderProducts = dto.OrderProducts
                    .Select(op => new OrderProduct
                    {
                        ProductId = op.ProductId,
                        Quantity = op.Quantity
                    })
                    .ToList()
            };
        }
    }
}
