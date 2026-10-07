using API.Dtos.Production;
using API.Infrastructure.ErrorHandling;

namespace API.Services.Production
{
    public interface IProductionService
    {
        Task<Result<ProductionDto>> CreateAsync(ProductionPostDto productionPostDto, CancellationToken cancellationToken);
        Task<Result<ProductionDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Result<List<ProductionDto>>> GetAllAsync(CancellationToken cancellationToken);
        Task<Result<List<ProductionDto>>> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
        Task<Result<ProductionDto>> UpdateAsync(int id, ProductionUpdateDto productionUpdateDto, CancellationToken cancellationToken);
        Task<Result<ProductionDto>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}