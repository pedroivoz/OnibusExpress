using Microsoft.EntityFrameworkCore;
using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Passengers;
using OniBusExpress.Models.Dtos.Ticket;
using OniBusExpress.Models.Entities;
using OniBusExpress.Services;

namespace OniBusExpress.Tests.Services;

public class PassengerServiceTests
{
    private readonly ApplicationDbContext context;
    private readonly PassengerService service;


    public PassengerServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(
                Guid.NewGuid().ToString())
            .Options;


        context = new ApplicationDbContext(options);

        service = new PassengerService(context);
    }

    [Fact]
    public void GetAllPassengersShouldReturnPassengers()
    {
        context.Passengers.Add(new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = "Pedro",
            Cpf = "12345678909",
            Email = "pedro@email.com",
            DateBorn = new DateOnly(1998, 1, 1)
        });

        context.SaveChanges();

        var result = service.GetAllPassengers();

        Assert.Single(result);
        Assert.Equal("Pedro", result.First().Name);
    }

    [Fact]
    public void GetPassengerByIdShouldReturnPassengerWhenExists()
    {
        var passengerId = Guid.NewGuid();

        context.Passengers.Add(new Passenger
        {
            PassengerId = passengerId,
            Name = "Maria",
            Cpf = "12345678909",
            Email = "maria@email.com",
            DateBorn = new DateOnly(1995, 5, 10)
        });

        context.SaveChanges();

        var result = service.GetPassengerById(passengerId);

        Assert.NotNull(result);
        Assert.Equal( "Maria", result.Name);
    }



    [Fact]
    public void GetPassengerByIdShouldThrowExceptionWhenPassengerDoesNotExist()
    {

        var id = Guid.NewGuid();

        Assert.Throws<NotFoundException>(() =>
        {
            service.GetPassengerById(id);
        });
    }

    [Fact]
    public void PassengerAddShouldCreatePassengerWhenDataIsValid()
    {

        var dto = new AddPassengerDto
        {
            Name = "João",
            Cpf = "12345678909",
            Email = "joao@email.com",
            DateBorn = new DateOnly(1990, 1, 1)
        };

        var result = service.PassengerAdd(dto);

        Assert.NotNull(result);
        Assert.Equal("João", result.Name);
        Assert.Equal("12345678909", result.Cpf);
        Assert.Single(context.Passengers);
    }

    [Fact]
    public void PassengerAddShouldThrowExceptionWhenCpfIsInvalid()
    {
        var dto = new AddPassengerDto
        {
            Name = "Carlos",
            Cpf = "11111111111",
            Email = "carlos@email.com",
            DateBorn = new DateOnly(1990, 1, 1)
        };

        Assert.Throws<BusinessException>(() =>
        {
            service.PassengerAdd(dto);
        });
    }

    [Fact]
    public void PassengerAddShouldThrowExceptionWhenCpfAlreadyExists()
    {
        context.Passengers.Add(new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = "Existente",
            Cpf = "12345678909",
            Email = "teste@email.com",
            DateBorn = new DateOnly(1990, 1, 1)
        });

        context.SaveChanges();

        var dto = new AddPassengerDto
        {
            Name = "Novo",
            Cpf = "12345678909",
            Email = "novo@email.com",
            DateBorn = new DateOnly(2000, 1, 1)
        };

        Assert.Throws<BusinessException>(() =>
        {
            service.PassengerAdd(dto);
        });

    }

    [Fact]
    public void GetOrCreatePassengerShouldReturnExistingPassengerWhenCpfExists()
    {
        var existingPassenger =
            new Passenger
            {
                PassengerId = Guid.NewGuid(),
                Name = "Pedro",
                Cpf = "12345678909",
                Email = "old@email.com",
                DateBorn = new DateOnly(1998, 1, 1)
            };

        context.Passengers.Add(existingPassenger);
        context.SaveChanges();

        var dto = new CreateTicketDto
        {
            Name = "Pedro Atualizado",
            Cpf = "12345678909",
            Email = "novo@email.com",
            DateBorn = new DateOnly(1998, 1, 1)
        };

        var result = service.GetOrCreatePassenger(dto);

        Assert.Equal(
            existingPassenger.PassengerId,
            result.PassengerId);

        Assert.Single(
            context.Passengers);
    }

    [Fact]
    public void GetOrCreatePassengerShouldCreatePassengerWhenCpfDoesNotExist()
    {
        var dto = new CreateTicketDto
        {
            Name = "Ana",
            Cpf = "12345678909",
            Email = "ana@email.com",
            DateBorn = new DateOnly(1997, 3, 5)
        };

        var result =
            service.GetOrCreatePassenger(dto);

        Assert.NotNull(result);
        Assert.Equal("Ana", result.Name);
        Assert.Single(context.Passengers);
    }


    [Fact]
    public void GetOrCreatePassengerShouldThrowExceptionWhenCpfIsInvalid()
    {
       
        var dto = new CreateTicketDto
        {
            Name = "Teste",
            Cpf = "00000000000",
            Email = "teste@email.com",
            DateBorn = new DateOnly(1995, 1, 1)
        };

        Assert.Throws<BusinessException>(() =>
        {
            service.GetOrCreatePassenger(dto);
        });

    }

}