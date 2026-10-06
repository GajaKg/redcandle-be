using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Stock;

public sealed record StockUpdateDto
{
    [Range(0, int.MaxValue)]
    public int Quantity { get; init; }
}