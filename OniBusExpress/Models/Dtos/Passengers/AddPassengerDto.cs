using System.ComponentModel.DataAnnotations;

namespace OniBusExpress.Models.Dtos.Passengers
{
    public class AddPassengerDto
    {
        [MaxLength(150)]
        public required string Name { get; set; }
        [MaxLength(11)]
        public required string Cpf { get; set; }
        [MaxLength(150)]
        public required string Email { get; set; }
        public DateOnly DateBorn { get; set; }
    }
}
