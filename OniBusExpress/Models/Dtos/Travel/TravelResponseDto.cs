namespace OniBusExpress.Models.Dtos.Travel
{
    public class TravelResponseDto
    {
        public Guid TravelId { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureDate { get; set; }
        public decimal Value { get; set; }
        public int AvailableSeats { get; set; }
    }
}
