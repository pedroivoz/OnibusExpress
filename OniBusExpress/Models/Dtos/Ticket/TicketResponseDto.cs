using OniBusExpress.Models.Enums;

public class TicketResponseDto
{
    public Guid TicketId { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string PassengerName { get; set; } = string.Empty;
    public string PassengerCpf { get; set; } = string.Empty;
    public string PassengerEmail { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public int SeatNumber { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime PurchaseDate { get; set; }
}