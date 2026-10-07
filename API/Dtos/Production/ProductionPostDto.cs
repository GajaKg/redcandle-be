using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Production
{
    public sealed record ProductionPostDto
    {
        [Required]
        public int ProductId { get; init; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; init; }
    }
}