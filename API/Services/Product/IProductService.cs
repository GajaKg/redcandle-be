using API.Dtos.Product;
using API.Infrastructure.ErrorHandling;

namespace API.Services.Product
{
    public interface IProductService
    {
        public Task<Result<List<ProductDto>>> GetAllAsync(CancellationToken cancellationToken);
        public Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken);
        public Task<Result<ProductDto>> CreateAsync(ProductPostDto productPostDto, CancellationToken cancellationToken);
        public Task<Result<ProductDto>> UpdateAsync(int id, ProductUpdateDto productUpdateDto, CancellationToken cancellationToken);
        public Task<Result<ProductDto>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}