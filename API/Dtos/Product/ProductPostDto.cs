using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Product
{
    public class ProductPostDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int StockCapacity { get; set; } = 0;
        public int Reserved { get; set; } = 0;
        [Required]
        public int CategoryId { get; set; }
    }
}