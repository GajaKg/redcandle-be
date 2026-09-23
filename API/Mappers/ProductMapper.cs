using API.Dtos.Product;
using API.Entities;

namespace API.Mappers
{
    public static class ProductMapper
    {
        public static ProductDto ToProductDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Quantity = product.Quantity,
                StockCapacity = product.StockCapacity,
                Reserved = product.Reserved,
                CategoryName = product.Category.Name
            };
        }

        public static Product FromProductPostDtoToProduct(this ProductPostDto productPostDto)
        {
            return new Product
            {
                Name = productPostDto.Name,
                Quantity = productPostDto.Quantity,
                StockCapacity = productPostDto.StockCapacity,
                Reserved = productPostDto.Reserved,
                CategoryId = productPostDto.CategoryId
            };
        }
    }
}