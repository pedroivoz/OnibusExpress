namespace OniBusExpress.Models.Dtos.Passengers
{
    public class PassengerResponseDto
    {
        public Guid PassengerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly DateBorn { get; set; }
    }
}
