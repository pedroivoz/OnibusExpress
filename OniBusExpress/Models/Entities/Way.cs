namespace OniBusExpress.Models.Entities
{
    public class Way
    {
        public Guid WayId { get; set; }
        public required string Origin { get; set; }
        public required string Destination { get; set; }
        public TimeSpan Duration { get; set; }
        public ICollection<Travel> Travels { get; set; } = [];
    }
}
