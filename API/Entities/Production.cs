namespace API.Entities
{
    public class Production
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime ProducedAt { get; set; } = DateTime.UtcNow;
        public Product Product { get; set; } = null!;
    }
}