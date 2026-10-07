using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Production
{
    public sealed record ProductionUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int Quantity { get; init; }
    }
}