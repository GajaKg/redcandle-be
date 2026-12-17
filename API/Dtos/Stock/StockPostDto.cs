using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Stock;

public sealed record StockPostDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }

    [Required]
    public string ProductName { get; init; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Quantity { get; init; }

    [Range(0, int.MaxValue)]
    public int Reserved { get; init; }
}