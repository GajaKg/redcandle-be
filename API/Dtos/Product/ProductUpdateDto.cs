using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Product
{
    public class ProductUpdateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int StockCapacity { get; set; }
        public int Reserved { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}