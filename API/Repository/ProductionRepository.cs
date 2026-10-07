using API.Data;
using API.Dtos.Production;
using API.Entities;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Repository
{
    public class ProductionRepository : IProductionRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Production> CreateAsync(Production production, CancellationToken cancellationToken)
        {
            await _context.Productions.AddAsync(production, cancellationToken);
            return production;
        }

        public async Task<ProductionDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Productions
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductionDto
                {
                    Id = p.Id,
                    ProductId = p.ProductId,
                    Quantity = p.Quantity,
                    ProducedAt = p.ProducedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Production?> GetEntityByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Productions
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<List<ProductionDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Productions
                .AsNoTracking()
                .OrderByDescending(p => p.ProducedAt)
                .Select(p => new ProductionDto
                {
                    Id = p.Id,
                    ProductId = p.ProductId,
                    Quantity = p.Quantity,
                    ProducedAt = p.ProducedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ProductionDto>> GetByProductIdAsync(int productId, CancellationToken cancellationToken)
        {
            return await _context.Productions
                .AsNoTracking()
                .Where(p => p.ProductId == productId)
                .OrderByDescending(p => p.ProducedAt)
                .Select(p => new ProductionDto
                {
                    Id = p.Id,
                    ProductId = p.ProductId,
                    Quantity = p.Quantity,
                    ProducedAt = p.ProducedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<Production?> UpdateAsync(int id, Production production, CancellationToken cancellationToken)
        {
            var existingProduction = await _context.Productions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (existingProduction is null)
            {
                return null;
            }

            existingProduction.ProductId = production.ProductId;
            existingProduction.Quantity = production.Quantity;
            existingProduction.ProducedAt = production.ProducedAt;

            return existingProduction;
        }

        public async Task<Production?> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var production = await _context.Productions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (production is null)
            {
                return null;
            }

            _context.Productions.Remove(production);

            return production;
        }
    }
}