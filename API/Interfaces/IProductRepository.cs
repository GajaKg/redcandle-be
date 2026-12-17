using API.Dtos.Product;
using API.Entities;

namespace API.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Product> CreateAsync(Product product, CancellationToken cancellationToken);
        Task<Product?> UpdateAsync(int id, ProductUpdateDto productUpdateDto, CancellationToken cancellationToken);
        void Delete(Product product);
        // Task<Product?> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<bool> ProductExistsAsync(int id, CancellationToken cancellationToken);
    }
}