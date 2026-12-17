using API.Data;
using API.Dtos.Category;
using API.Dtos.Stock;
using API.Entities;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Repository;

public class StockRepository : IStockRepository
{
    private readonly ApplicationDBContext _context;

    public StockRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StockDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p.Category)
            .Select(p => new StockDto
            {
                Id = p.Id,
                Quantity = p.Quantity,
                Reserved = p.Reserved,
                Product = new Dtos.Product.ProductDto
                {
                    Id = p.Product.Id,
                    Name = p.Product.Name,
                    Category = new StockCategoryDto
                    (
                        p.Product.Category.Id,
                        p.Product.Category.Name
                    ),
                },
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Stock> CreateAsync(Stock stock, CancellationToken cancellationToken)
    {
        await _context.Stocks.AddAsync(stock, cancellationToken);

        // await _context.SaveChangesAsync(cancellationToken);

        return stock;
    }

    public async Task<Stock?> GetByProductIdAsync(int productId, CancellationToken cancellationToken)
    {
        return await _context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ProductId == productId, cancellationToken);
    }

    public async Task<Stock?> GetByProductIdWithTrackingAsync(int productId, CancellationToken cancellationToken)
    {
        return await _context.Stocks
            .FirstOrDefaultAsync(s => s.ProductId == productId, cancellationToken);
    }

    public async Task<Stock?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Stock?> GetByIdTrackedAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Stocks
            .Include(s => s.Product)
                .ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Stock?> UpdateAsync(int id, Stock stock, CancellationToken cancellationToken)
    {
        var stockEntity = await _context.Stocks
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (stockEntity is null)
        {
            return null;
        }

        stockEntity.Quantity = stock.Quantity;

        return stockEntity;
    }

    public async Task<Stock?> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var stock = await _context.Stocks
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (stock is null)
        {
            return null;
        }

        _context.Stocks.Remove(stock);

        await _context.SaveChangesAsync(cancellationToken);

        return stock;
    }


    public async Task LoadCategoryAsync(Product product, CancellationToken cancellationToken)
    {
        await _context.Entry(product)
            .Reference(p => p.Category)
            .LoadAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}