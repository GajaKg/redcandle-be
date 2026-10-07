using API.Dtos.Production;
using API.Entities;

namespace API.Mappers;

public static class ProductionMapper
{
    public static ProductionDto ToProductionDto(this Production production)
    {
        return new ProductionDto
        {
            Id = production.Id,
            ProductId = production.ProductId,
            Quantity = production.Quantity,
            ProducedAt = production.ProducedAt
        };
    }

    public static Production ToProduction(this ProductionPostDto dto)
    {
        return new Production
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity
        };
    }
}