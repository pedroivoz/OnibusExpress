namespace OniBusExpress.Models.Entities
{
    public class Travel
    {

            public Guid TravelId { get; set; }
            public Guid WayId { get; set; }
            public Way Way { get; set; } = null!;
            public DateTime DepartureDate { get; set; }
            public decimal Value { get; set; }
            public int Seats { get; set; }
            public bool IsActive { get; set; } = true;
            public ICollection<Ticket> Tickets { get; set; } = [];


    }
}
