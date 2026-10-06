using System.Linq.Expressions;
using API.Dtos.Product;
using API.Entities;

namespace API.Mappers
{
    public static class ProductMapper
    {
        public static Expression<Func<Product, ProductDto>> ToProductDtoExpression =
            product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                StockCapacity = product.StockCapacity,
                Reserved = product.Reserved,
                CategoryName = product.Category.Name
            };
        public static ProductDto ToProductDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                StockCapacity = product.StockCapacity,
                Reserved = product.Reserved,
                CategoryName = product.Category.Name
            };
        }
        public static Product ToProductFromPostDto(this ProductPostDto product)
        {
            return new Product
            {
                Name = product.Name,
                StockCapacity = product.StockCapacity,
                Reserved = product.Reserved,
                CategoryId = product.CategoryId,
            };
        }

        public static Product FromProductPostDtoToProduct(this ProductPostDto productPostDto)
        {
            return new Product
            {
                Name = productPostDto.Name,
                StockCapacity = productPostDto.StockCapacity,
                Reserved = productPostDto.Reserved,
                CategoryId = productPostDto.CategoryId
            };
        }
    }
}