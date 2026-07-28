namespace OniBusExpress.Models.Dtos.Travel
{
    public class CreateTravelDto
    {
        public Guid WayId { get; set; }
        public DateTime DepartureDate { get; set; }
        public decimal Value { get; set; }
        public int Seats { get; set; }
    }
}
