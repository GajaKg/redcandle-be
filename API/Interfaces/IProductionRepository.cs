using API.Dtos.Production;
using API.Entities;

namespace API.Interfaces
{
    public interface IProductionRepository
    {
        Task<Production> CreateAsync(Production production, CancellationToken cancellationToken);
        Task<ProductionDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<List<ProductionDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<List<ProductionDto>> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
        Task<Production?> UpdateAsync(int id, Production production, CancellationToken cancellationToken);
        Task<Production?> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Production?> GetEntityByIdAsync(int id, CancellationToken cancellationToken);
    }
}