using API.Data;
using API.Dtos.Product;
using API.Interfaces;
using API.Mappers;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Select(ProductMapper.ToProductDtoExpression)
                .ToListAsync(cancellationToken);
        }

        public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(ProductMapper.ToProductDtoExpression)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(product, cancellationToken);
            // await _context.SaveChangesAsync(cancellationToken);
            return product;
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        // public async Task<Product?> DeleteAsync(int id, CancellationToken cancellationToken)
        // {
        //     var product = await _context.Products
        //         .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        //     if (product is null)
        //         return null;

        //     _context.Products.Remove(product);

        //     await _context.SaveChangesAsync(cancellationToken);

        //     return product;
        // }

        public async Task<Product?> UpdateAsync(int id, ProductUpdateDto productUpdateDto, CancellationToken cancellationToken)
        {
            var productModel = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken: cancellationToken);

            if (productModel == null) return null;

            productModel.Name = productUpdateDto.Name;
            productModel.CategoryId = productUpdateDto.CategoryId;

            await _context.SaveChangesAsync(cancellationToken);

            return productModel;
        }

        public async Task<bool> ProductExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products.AnyAsync(o => o.Id == id, cancellationToken: cancellationToken);
        }

        public void DeleteAsync(Product product)
        {
            throw new NotImplementedException();
        }
    }
}