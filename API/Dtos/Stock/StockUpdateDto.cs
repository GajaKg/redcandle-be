using System.ComponentModel.DataAnnotations;
using API.Dtos.Product;

namespace API.Dtos.Stock;

public sealed record StockUpdateDto
{
    [Range(0, int.MaxValue)]
    public int Quantity { get; init; }
    public int Reserved { get; init; }
    public StockProductUpdateDto? Product { get; init; }
}

public sealed record StockProductUpdateDto
{
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required] 
        public int CategoryId { get; set; }
}