using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OniBusExpress.Controllers;
using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Ticket;
using OniBusExpress.Models.Entities;
using OniBusExpress.Models.Enums;
using OniBusExpress.Services;

namespace OniBusExpress.Tests.Controllers;

public class TicketsControllerTests
{
    private readonly ApplicationDbContext context;
    private readonly TicketsController controller;
    public TicketsControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(
                Guid.NewGuid().ToString())
            .Options;

        context = new ApplicationDbContext(options);

        var passengerService = new PassengerService(context);
        var ticketsService = new TicketsService(context,passengerService);

        controller = new TicketsController(
            ticketsService);
    }

    [Fact]
    public void GetAllTicketsShouldReturnOk()
    {       
        var result = controller.GetAllTickets();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public void GetTicketByIdShouldThrowNotFoundExceptio_WhenTicketDoesNotExist()
    {
        var id = Guid.NewGuid();   
        var exception = Assert.Throws<NotFoundException>(() =>
        {
            controller.GetTicketById(id);
        });

        Assert.Equal( "Passagem não encontrada.",exception.Message);
    }

    [Fact]
    public void GetTicketByIdShouldReturnOkWhenTicketExists()
    {
        var ticket = CreateTicket();
        var result = controller.GetTicketById(ticket.TicketId); 

        var ok =  
        Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public void AddTicketShouldReturnCreatedWhenDataIsValid()
    {
        
        var travel = CreateTravel();
        var dto = new CreateTicketDto
        {
            TravelId = travel.TravelId,
            Name = "Pedro",
            Email = "pedro@email.com",
            Cpf = "52998224725",
            DateBorn = new DateOnly(1998, 1, 1),
            SeatNumber = 1
        };
  
        var result = controller.AddTicket(dto);
        var created =
            Assert.IsType<CreatedAtActionResult>(
                result.Result);
        Assert.NotNull(created.Value);
        Assert.Equal(
            nameof(TicketsController.GetTicketById),
            created.ActionName);
    }

    [Fact]
    public void CancelTicketShouldReturnOkWhenTicketIsValid()
    {       
        var ticket = CreateTicket();
        var result = controller.CancelTicket(ticket.TicketId);        
        var ok =
            Assert.IsType<OkObjectResult>(
                result.Result);
        Assert.NotNull(ok.Value);
    }
    private Travel CreateTravel()
    {
        var way = new Way
        {
            WayId = Guid.NewGuid(),
            Origin = "Fortaleza",
            Destination = "Recife",
            Duration = TimeSpan.FromHours(8)
        };
        var travel = new Travel
        {
            TravelId = Guid.NewGuid(),
            WayId = way.WayId,
            Way = way,
            DepartureDate = DateTime.Now.AddDays(5),
            Value = 150,
            Seats = 40,
            IsActive = true
        };

        context.Ways.Add(way);
        context.Travels.Add(travel);
        context.SaveChanges();

        return travel;
    }



    private Ticket CreateTicket()
    {
        var travel = CreateTravel();
        var passenger = new Passenger
        {
            PassengerId = Guid.NewGuid(),
            Name = "Pedro",
            Email = "pedro@email.com",
            Cpf = "52998224725",
            DateBorn = new DateOnly(1998, 1, 1)
        };
        var ticket = new Ticket
        {
            TicketId = Guid.NewGuid(),
            TravelId = travel.TravelId,
            PassengerId = passenger.PassengerId,
            Travel = travel,
            Passenger = passenger,
            SeatNumber = 1,
            Status = TicketStatus.Active,
            TicketNumber = "ABC-12345"
        };


        context.Passengers.Add(passenger);
        context.Tickets.Add(ticket);
        context.SaveChanges();

        return ticket;
    }
}