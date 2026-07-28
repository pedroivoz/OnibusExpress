namespace OniBusExpress.Models.Dtos.Ticket
{
    public class CreateTicketDto
    {
        public Guid TravelId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Cpf { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateOnly DateBorn { get; set; }

        public int SeatNumber { get; set; }
    }
}
