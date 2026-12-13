using API.Dtos.Product;

namespace API.Dtos.Stock;

public sealed record StockDto
{
    public int Id { get; init; }
    // public int ProductId { get; init; }
    public int Quantity { get; init; }
    public int Reserved { get; init; }
    public ProductDto? Product { get; set; }
}