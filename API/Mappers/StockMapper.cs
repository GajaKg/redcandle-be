using API.Dtos.Stock;
using API.Entities;

namespace API.Mappers;

public static class StockMapper
{
    public static StockDto ToStockDto(this Stock stock)
    {
        return new StockDto
        {
            Id = stock.Id,
            // ProductId = stock.ProductId,
            Quantity = stock.Quantity
        };
    }

    // public static Stock ToStock(this StockPostDto stockPostDto)
    // {
    //     return new Stock
    //     {
    //         ProductId = stockPostDto.ProductId,
    //         Quantity = stockPostDto.Quantity
    //     };
    // }
}