
namespace OniBusExpress.Models.Entities
{
    public class Passenger
    {       
            public Guid PassengerId { get; set; }
            public required string Name { get; set; }
            public required string Cpf { get; set; }
            public required string Email { get; set; }
            public DateOnly DateBorn { get; set; }
            public ICollection<Ticket> Tickets { get; set; } = [];



    }
}
