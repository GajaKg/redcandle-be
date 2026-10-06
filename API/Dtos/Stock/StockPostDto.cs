using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Stock;

public sealed record StockPostDto
{
    [Required]
    public int ProductId { get; init; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; init; }
}