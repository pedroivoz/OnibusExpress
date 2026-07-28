using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Passengers;
using OniBusExpress.Models.Dtos.Ticket;
using OniBusExpress.Models.Entities;
using OniBusExpress.Utilities;

namespace OniBusExpress.Services;

public class PassengerService
{
    private readonly ApplicationDbContext dbContext;
    public PassengerService(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public List<PassengerResponseDto> GetAllPassengers()
    {
        return dbContext.Passengers
            .Select(MapToResponse)
            .ToList();
    }
    public PassengerResponseDto GetPassengerById(Guid id)
    {
        var passenger = dbContext.Passengers
            .FirstOrDefault(p => p.PassengerId == id);

        if (passenger == null)
            throw new NotFoundException("Passageiro não encontrado.");

        return MapToResponse(passenger);
    }
    public PassengerResponseDto PassengerAdd(AddPassengerDto dto)
    {
        dto.Cpf = CpfValidator.Normalize(dto.Cpf);

        if (!CpfValidator.IsValid(dto.Cpf))
            throw new BusinessException("CPF inválido.");
        if (ExistsByCpf(dto.Cpf))
            throw new BusinessException(
                "Já existe um passageiro cadastrado com este CPF.");

        var passenger = new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = dto.Name,
            Cpf = dto.Cpf,
            Email = dto.Email,
            DateBorn = dto.DateBorn
        };

        dbContext.Passengers.Add(passenger);
        dbContext.SaveChanges();

        return MapToResponse(passenger);
    }
    public Passenger GetOrCreatePassenger(CreateTicketDto dto)
    {
        dto.Cpf = CpfValidator.Normalize(dto.Cpf);
        if (!CpfValidator.IsValid(dto.Cpf))
            throw new BusinessException("CPF inválido.");

        var passenger = dbContext.Passengers
            .FirstOrDefault(p => p.Cpf == dto.Cpf);

        if (passenger != null)
        {
            passenger.Name = dto.Name;
            passenger.Email = dto.Email;

            return passenger;
        }

        passenger = new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Cpf = dto.Cpf,
            DateBorn = dto.DateBorn
        };

        dbContext.Passengers.Add(passenger);
        dbContext.SaveChanges();

        return passenger;
    }
    private bool ExistsByCpf(string cpf)
    {
        return dbContext.Passengers
            .Any(p => p.Cpf == cpf);
    }

    private PassengerResponseDto MapToResponse(
        Passenger passenger)
    {
        return new PassengerResponseDto
        {
            PassengerId = passenger.PassengerId,
            Name = passenger.Name,
            Cpf = passenger.Cpf,
            Email = passenger.Email,
            DateBorn = passenger.DateBorn
        };
    }
}