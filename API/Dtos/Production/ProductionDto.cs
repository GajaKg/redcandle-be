namespace API.Dtos.Production
{
    public sealed record ProductionDto
    {
        public int Id { get; init; }

        public int ProductId { get; init; }

        public int Quantity { get; init; }

        public DateTime ProducedAt { get; init; }
    }
}