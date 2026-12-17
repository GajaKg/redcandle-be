using API.Dtos.Stock;
using API.Entities;

namespace API.Interfaces;

public interface IStockRepository
{
    Task<IEnumerable<StockDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<Stock> CreateAsync(Stock stock, CancellationToken cancellationToken);

    Task<Stock?> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
    
    Task<Stock?> GetByProductIdWithTrackingAsync(int productId, CancellationToken cancellationToken);

    Task<Stock?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Stock?> GetByIdTrackedAsync(int id, CancellationToken cancellationToken);

    Task<Stock?> UpdateAsync(int id, Stock stock, CancellationToken cancellationToken);

    Task<Stock?> DeleteAsync(int id,  CancellationToken cancellationToken);

    Task LoadCategoryAsync(Product product, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}