namespace OniBusExpress.Models.Dtos.Travel
{
    public class TravelSearchDto
    {
        public string? Origin { get; set; }

        public string? Destination { get; set; }

        public DateOnly? DepartureDate { get; set; }
    }
}
