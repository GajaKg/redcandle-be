using System.ComponentModel.DataAnnotations;

namespace API.Entities
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public bool IsArchived { get; set; } = false;
        public List<Production> Productions { get; set; } = [];
        public List<OrderProduct> OrderProducts { get; set; } = [];
        public Stock Stock { get; set; } = null!;
    }

}