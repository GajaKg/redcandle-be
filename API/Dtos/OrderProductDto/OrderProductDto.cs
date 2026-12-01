using System.ComponentModel.DataAnnotations;

namespace API.Dtos.OrderProductDto
{
    public sealed record ProductOrderPostDto
    {
        public int ProductId { get; set; }
        
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}