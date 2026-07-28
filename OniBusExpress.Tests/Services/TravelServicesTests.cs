using Microsoft.EntityFrameworkCore;
using OniBusExpress.Data;
using OniBusExpress.Models.Dtos.Travel;
using OniBusExpress.Models.Entities;
using OniBusExpress.Services;

namespace OniBusExpress.Tests.Services;

public class TravelsServiceTests
{
    private readonly ApplicationDbContext context;
    private readonly TravelsService service;

    public TravelsServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new ApplicationDbContext(options);
        service = new TravelsService(context);
    }

    private Way CreateWay(
        string origin = "Fortaleza",
        string destination = "Recife")
    {
        var way = new Way
        {
            WayId = Guid.NewGuid(),
            Origin = origin,
            Destination = destination,
            Duration = TimeSpan.FromHours(8)
        };

        context.Ways.Add(way);
        context.SaveChanges();

        return way;
    }


    private Travel CreateTravel(
        Way way,
        bool active = true)
    {
        var travel = new Travel
        {
            TravelId = Guid.NewGuid(),
            WayId = way.WayId,
            Way = way,
            DepartureDate = DateTime.Now.AddDays(5),
            Value = 150,
            Seats = 40,
            IsActive = active,
            Tickets = []
        };

        context.Travels.Add(travel);
        context.SaveChanges();

        return travel;
    }

    [Fact]
    public void GetAllTravelsShouldReturnAllTravels()
    {
        var way = CreateWay();
        CreateTravel(way);

        var result = service.GetAllTravels();

        Assert.Single(result);
        Assert.Equal("Fortaleza", result[0].Origin);
        Assert.Equal("Recife", result[0].Destination);
    }

    [Fact]
    public void SearchTravelsShouldReturnByOrigin()
    {
        var way1 = CreateWay(
            "Fortaleza",
            "Recife");

        var way2 = CreateWay(
            "Natal",
            "João Pessoa");

        CreateTravel(way1);
        CreateTravel(way2);

        var result = service.SearchTravels(
            new TravelSearchDto
            {
                Origin = "Fortaleza"
            });

        Assert.Single(result);
        Assert.Equal(
            "Fortaleza",
            result[0].Origin);
    }

    [Fact]
    public void SearchTravelsShouldReturnByDestination()
    {
        var way1 = CreateWay(
            "Fortaleza",
            "Recife");

        var way2 = CreateWay(
            "Natal",
            "Salvador");

        CreateTravel(way1);
        CreateTravel(way2);

        var result = service.SearchTravels(
            new TravelSearchDto
            {
                Destination = "Recife"
            });

        Assert.Single(result);
        Assert.Equal(
            "Recife",
            result[0].Destination);
    }

    [Fact]
    public void SearchTravelsShouldReturnByDate()
    {
        var way = CreateWay();
        var travel = CreateTravel(way);
        var result = service.SearchTravels(
            new TravelSearchDto
            {
                DepartureDate =
                    DateOnly.FromDateTime(
                        travel.DepartureDate)
            });

        Assert.Single(result);
    }

    [Fact]
    public void SearchTravelsShouldReturnUsingAllFilters()
    {
        var way = CreateWay(
            "Fortaleza",
            "Recife");

        var travel = CreateTravel(way);

        var result = service.SearchTravels(
            new TravelSearchDto
            {
                Origin = "Fortaleza",
                Destination = "Recife",
                DepartureDate =
                    DateOnly.FromDateTime(
                        travel.DepartureDate)
            });

        Assert.Single(result);
    }

    [Fact]
    public void SearchTravelsShouldIgnoreInactiveTravels()
    {
        var way = CreateWay();

        CreateTravel(
            way,
            active: false);

        var result = service.SearchTravels(
            new TravelSearchDto());

        Assert.Empty(result);
    }

    [Fact]
    public void SearchTravelsShouldCalculateAvailableSeats()
    {
        var way = CreateWay();
        var travel = CreateTravel(way);
        var ticket = new Ticket
        {
            TicketId = Guid.NewGuid(),
            TravelId = travel.TravelId,
            PassengerId = Guid.NewGuid(),
            SeatNumber = 1,
            TicketNumber = "ABC-12345",
            Status = Models.Enums.TicketStatus.Active
        };

        context.Tickets.Add(ticket);
        context.SaveChanges();

        var result = service.SearchTravels(
            new TravelSearchDto());

        Assert.Equal(
            39,
            result[0].AvailableSeats);
    }

    [Fact]
    public void AddTravelShouldCreateTravelSuccessfully()
    {
        var way = CreateWay();
        var dto = new CreateTravelDto
        {
            WayId = way.WayId,
            DepartureDate =
                DateTime.Now.AddDays(10),
            Value = 200,
            Seats = 50
        };
        var result =
            service.AddTravel(dto);

        Assert.NotEqual(
            Guid.Empty,
            result.TravelId);

        Assert.Equal(
            way.WayId,
            result.WayId);

        Assert.Equal(
            50,
            result.Seats);
    }
}