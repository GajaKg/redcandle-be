using API.Dtos.Category;
using API.Entities;

namespace API.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryDto ToCategoryDto(this Category category)
        {
            return new CategoryDto(
             category.Id,
             category.Name,
             category.Products.Select(p => p.ToProductDto()).ToList()
         );
        }
    }
}