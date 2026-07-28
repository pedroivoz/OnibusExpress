using Microsoft.EntityFrameworkCore;
using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Ticket;
using OniBusExpress.Models.Entities;
using OniBusExpress.Models.Enums;
using OniBusExpress.Services;

namespace OniBusExpress.Tests.Services;

public class TicketsServiceTests
{
    private readonly ApplicationDbContext context;
    private readonly TicketsService service;


    public TicketsServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        context = new ApplicationDbContext(options);
        var passengerService = new PassengerService(context);

        service = new TicketsService(
            context,
            passengerService);
    }


    private Travel CreateTravel(
        DateTime? departureDate = null,
        bool active = true,
        int seats = 40)
    {
        var way = new Way
        {
            WayId = Guid.NewGuid(),
            Origin = "Fortaleza",
            Destination = "Natal",
            Duration = TimeSpan.FromHours(6)
        };


        var travel = new Travel
        {
            TravelId = Guid.NewGuid(),
            WayId = way.WayId,
            Way = way,
            DepartureDate = departureDate ?? DateTime.Now.AddDays(1),
            Value = 150,
            Seats = seats,
            IsActive = active
        };


        context.Ways.Add(way);
        context.Travels.Add(travel);
        context.SaveChanges();


        return travel;
    }


    private CreateTicketDto CreateDto(Guid travelId, int seat = 10)
    {
        return new CreateTicketDto
        {
            TravelId = travelId,
            Name = "Pedro Ivo",
            Email = "pedro@email.com",
            Cpf = "52998224725",
            DateBorn = new DateOnly(1998, 1, 1),
            SeatNumber = seat
        };
    }

    [Fact]
    public void AddTicketShouldCreateTicketWhenDataIsValid()
    {
        var travel = CreateTravel();
        var dto = CreateDto(travel.TravelId);
        var result = service.AddTicket(dto);


        Assert.NotNull(result);
        Assert.Equal(TicketStatus.Active,result.Status);

        Assert.Equal(10, result.SeatNumber);

        Assert.Single(context.Tickets);
    }

    [Fact]
    public void AddTicketShouldCreatePassengerWhenCpfDoesNotExist()
    {
        var travel = CreateTravel();
        var dto = CreateDto(travel.TravelId);

        service.AddTicket(dto);

        Assert.Single(context.Passengers);
    }



    [Fact]
    public void AddTicket_ShouldUseExistingPassenger_WhenCpfAlreadyExists()
    {
        var travel = CreateTravel();
        var passenger = new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = "Pedro",
            Email = "old@email.com",
            Cpf = "52998224725",
            DateBorn = new DateOnly(1998, 1, 1)
        };


        context.Passengers.Add(passenger);
        context.SaveChanges();

        var dto = CreateDto(travel.TravelId);

        service.AddTicket(dto);

        Assert.Single(context.Passengers);
    }

    [Fact]
    public void AddTicketShouldThrowExceptionWhenSeatAlreadyOccupied()
    {
        var travel = CreateTravel();

        var passenger = new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = "Teste",
            Email = "teste@email.com",
            Cpf = "11122233344",
            DateBorn = new DateOnly(1990, 1, 1)
        };

        var ticket = new Ticket
        {
            TicketId = Guid.NewGuid(),
            TravelId = travel.TravelId,
            PassengerId = passenger.PassengerId,
            Passenger = passenger,
            Travel = travel,
            SeatNumber = 10,
            Status = TicketStatus.Active,
            TicketNumber = "ABC-12345"
        };

        context.Passengers.Add(passenger);
        context.Tickets.Add(ticket);
        context.SaveChanges();

        var dto = CreateDto(
            travel.TravelId,10);

        Assert.Throws<BusinessException>(
            () => service.AddTicket(dto));
    }

    [Fact]
    public void AddTicketShouldThrowExceptionWhenTravelAlreadyPassed()
    {
        var travel = CreateTravel(
            DateTime.Now.AddHours(-1));

        var dto = CreateDto(travel.TravelId);

        var exception =
            Assert.Throws<NotFoundException>(
                () => service.AddTicket(dto));

        Assert.Equal( "Não é possível reservar uma viagem já realizada.",exception.Message);
    }

    [Fact]
    public void AddTicketShouldThrowExceptionWhenTravelInactive()
    {
        var travel = CreateTravel(active: false);
        var dto = CreateDto(travel.TravelId);

        Assert.Throws<NotFoundException>(
            () => service.AddTicket(dto));
    }

    [Fact]
    public void AddTicketShouldThrowExceptionWhenSeatIsInvalid()
    {
        var travel = CreateTravel(seats: 20);
        var dto = CreateDto(travel.TravelId,30);

        Assert.Throws<BusinessException>(
            () => service.AddTicket(dto));
    }

    [Fact]
    public void CancelTicketShouldCancelWhenMoreThanTwoHoursBeforeDeparture()
    {
        var travel = CreateTravel();
        var dto = CreateDto(travel.TravelId);
        var ticket = service.AddTicket(dto);

        var result = service.CancelTicketById(ticket.TicketId);

        Assert.Equal(TicketStatus.Cancelled, result.Status);
    }

    [Fact]
    public void CancelTicketShouldThrowExceptionWhenAlreadyCancelled()
    {
        var travel = CreateTravel();
        var ticket =service.AddTicket(CreateDto(travel.TravelId));

        service.CancelTicketById(ticket.TicketId);

        Assert.Throws<BusinessException>(
            () => service.CancelTicketById(ticket.TicketId));
    }

    [Fact]
    public void CancelTicketShouldThrowExceptionWhenDepartureIsLessThanTwoHours()
    {
        var travel = CreateTravel(DateTime.Now.AddHours(1));
        var ticket = service.AddTicket(CreateDto(travel.TravelId));

        Assert.Throws<BusinessException>(
            () => service.CancelTicketById(ticket.TicketId));
    }

    [Fact]
    public void AddTicketShouldGenerateTicketNumberWithCorrectFormat()
    {
        var travel = CreateTravel();
        var ticket =service.AddTicket(CreateDto(travel.TravelId));

        Assert.Matches(
            @"^[A-Z]{3}-\d{5}$",
            ticket.TicketNumber);
    }

    [Fact]
    public void AddTicketShouldGenerateUniqueTicketNumbers()
    {
        var travel = CreateTravel();
        var ticket1 = service.AddTicket(CreateDto(travel.TravelId, 1));
        var ticket2 = service.AddTicket(CreateDto(travel.TravelId, 2));

        Assert.NotEqual(
            ticket1.TicketNumber,
            ticket2.TicketNumber);
    }
}