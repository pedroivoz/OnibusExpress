namespace OniBusExpress.Models.Dtos.Way
{
    public class CreateWayDto
    {
        public required string Origin { get; set; }
        public required string Destination { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
