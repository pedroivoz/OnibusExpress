using OniBusExpress.Models.Enums;

namespace OniBusExpress.Models.Entities
{
    public class Ticket
    {
        public Guid TicketId { get; set; }
        public Guid TravelId { get; set; }
        public Travel Travel { get; set; } = null!;
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = null!;
        public required int SeatNumber { get; set; }
        public required TicketStatus Status { get; set; }
        public required String TicketNumber { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;


    }
}
