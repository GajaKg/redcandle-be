using API.Dtos.Stock;
using API.Infrastructure.ErrorHandling;

namespace API.Services.Stock
{
    public interface IStockService
    {
        Task<Result<IEnumerable<StockDto>>> GetByAllAsync(CancellationToken cancellationToken);
        Task<Result<StockDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Result<StockDto>> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
        Task<Result<StockDto>> CreateAsync(StockPostDto stockPostDto, CancellationToken cancellationToken);
        Task<Result<StockDto>> UpdateAsync(int id, StockUpdateDto stockUpdateDto, CancellationToken cancellationToken);
        Task<Result<StockDto>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}