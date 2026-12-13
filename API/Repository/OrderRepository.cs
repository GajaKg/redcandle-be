
using API.Data;
using API.Dtos.Order;
using API.Interfaces;
using API.Entities;
using Microsoft.EntityFrameworkCore;
using API.Dtos.Customer;
using API.Mappers;

namespace API.Repository
{
    public class OrderRepository : IOrderRepository
    {

        private readonly ApplicationDBContext _context;

        public OrderRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    Date = o.Date,
                    DateDelivery = o.DateDelivery,
                    Paid = o.Paid,
                    Delivered = o.Delivered,
                    Note = o.Note,
                    OrderProducts = o.OrderProducts
                        .Select(op => new OrderProductDto
                        {
                            Id = op.Id,
                            ProductId = op.ProductId,
                            Name = op.Product.Name,
                            Quantity = op.Quantity
                        })
                        .ToList(),
                    Customer = new OrderCustomerDto
                    {
                        Id = o.Customer.Id,
                        Name = o.Customer.Name,
                        Contact = o.Customer.Contact
                    },
                })
                .ToListAsync(cancellationToken);

            return orders;
        }

        public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.Id == id)
                .Select(OrderMapper.ToOrderDtoV2)
                // .Select(o => new OrderDto
                // {
                //     Id = o.Id,
                //     Date = o.Date,
                //     Paid = o.Paid,
                //     Delivered = o.Delivered,
                //     Note = o.Note,
                //     Customer = new OrderCustomerDto
                //     {
                //         Id = o.Customer.Id,
                //         Name = o.Customer.Name,
                //         Contact = o.Customer.Contact
                //     },
                //     OrderProducts = o.OrderProducts
                //         .Select(op => new OrderProductDto
                //         {
                //             Id = op.ProductId,
                //             Name = op.Product.Name,
                //             Quantity = op.Quantity
                //         })
                //         .ToList()
                // })
                .FirstOrDefaultAsync(cancellationToken);
            // return await _context.Orders
            //     .Include(o => o.Customer)
            //     .Include(o => o.OrderProducts)
            //         .ThenInclude(op => op.Product)
            //     .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
        }

        public async Task<List<OrderDto>> GetOrdersByClientIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.CustomerId == id)
                .OrderBy(o => o.Date)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    Date = o.Date,
                    DateDelivery = o.DateDelivery,
                    Paid = o.Paid,
                    Delivered = o.Delivered,
                    Note = o.Note,
                    OrderProducts = o.OrderProducts
                        .Select(op => new OrderProductDto
                        {
                            Id = op.ProductId,
                            Name = op.Product.Name,
                            Quantity = op.Quantity
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<Order?> CreateAsync(Order customerOrder, CancellationToken cancellationToken)
        {
            await _context.Orders.AddAsync(customerOrder, cancellationToken);
            return customerOrder;
            // var saved = await _context.SaveChangesAsync(cancellationToken) > 0;

            // if (saved)
            //     return customerOrder;

            // return null;
        }

        public async Task<Order?> UpdateAsync(int id, Order customerOrder, CancellationToken cancellationToken)
        {
            Order? order = await _context.Orders
                .Include(o => o.OrderProducts)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (order is null) return null;

            // order.Date = customerOrder.Date;
            order.DateDelivery = customerOrder.DateDelivery;
            order.Delivered = customerOrder.Delivered;
            order.Note = customerOrder.Note;
            order.Paid = customerOrder.Paid;
            // order.CustomerId = customerOrder.CustomerId;
            var incomingProductIds = customerOrder.OrderProducts
                .Select(p => p.ProductId)
                .ToHashSet();

            // Remove lines omitted from the incoming request.
            var removedLines = order.OrderProducts
                .Where(p => !incomingProductIds.Contains(p.ProductId))
                .ToList();

            _context.OrderProducts.RemoveRange(removedLines);

            foreach (var incomingLine in customerOrder.OrderProducts)
            {
                var existingLine = order.OrderProducts
                    .FirstOrDefault(p => p.ProductId == incomingLine.ProductId);

                if (existingLine is not null)
                {
                    existingLine.Quantity = incomingLine.Quantity;
                }
                else
                {
                    order.OrderProducts.Add(new OrderProduct
                    {
                        OrderId = order.Id,
                        ProductId = incomingLine.ProductId,
                        Quantity = incomingLine.Quantity
                    });
                }
            }

            // await _context.SaveChangesAsync(cancellationToken);
            return order;
        }

        public async Task<Order?> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            Order? order = await _context.Orders
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (order is null) return null;

            _context.Orders.Remove(order);
            return order;
        }

        public async Task<bool> OrderExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Orders.AnyAsync(o => o.Id == id, cancellationToken: cancellationToken);
        }
    }
}