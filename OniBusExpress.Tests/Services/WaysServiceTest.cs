using Microsoft.EntityFrameworkCore;
using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Way;
using OniBusExpress.Models.Entities;
using OniBusExpress.Services;

namespace OniBusExpress.Tests.Services;

public class WaysServiceTests
{
    private readonly ApplicationDbContext context;
    private readonly WaysService service;
    public WaysServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new ApplicationDbContext(options);
        service = new WaysService(context);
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

    [Fact]
    public void GetAllWaysShouldReturnAllWays()
    {
        CreateWay();
        var result = service.GetAllWays();

        Assert.Single(result);
        Assert.Equal("Fortaleza",result[0].Origin);

        Assert.Equal("Recife", result[0].Destination);
    }

    [Fact]
    public void GetWayByIdShouldReturnWay()
    {
        var way = CreateWay();
        var result = service.GetWayById(way.WayId);

        Assert.NotNull(result);
        Assert.Equal(way.WayId,result!.WayId);
    }

    [Fact]
    public void GetWayByIdShouldReturnNullWhenWayNotFound()
    {
        var result = service.GetWayById(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public void AddWayShouldCreateWaySuccessfully()
    {
        var dto = new CreateWayDto
        {
            Origin = "Fortaleza",
            Destination = "Natal",
            Duration = TimeSpan.FromHours(6)
        };
        var result = service.AddWay(dto);

        Assert.NotEqual(Guid.Empty, result.WayId);
        Assert.Equal("Fortaleza", result.Origin);
        Assert.Equal("Natal", result.Destination);
        Assert.Equal(TimeSpan.FromHours(6), result.Duration);
    }

    [Fact]
    public void AddWayShouldTrimOriginAndDestination()
    {
        var dto = new CreateWayDto
        {
            Origin = "  Fortaleza  ",
            Destination = "  Recife ",
            Duration = TimeSpan.FromHours(8)
        };

        var result = service.AddWay(dto);

        Assert.Equal("Fortaleza",result.Origin);
        Assert.Equal("Recife", result.Destination);
    }

    [Fact]
    public void AddWayShouldThrowBusinessExceptionWhenWayAlreadyExists()
    {
        CreateWay("Fortaleza", "Recife");

        var dto = new CreateWayDto
        {
            Origin = "Fortaleza",
            Destination = "Recife",
            Duration = TimeSpan.FromHours(8)
        };
        var exception =
            
        Assert.Throws<BusinessException>(
                () => service.AddWay(dto));
        Assert.Equal("Já existe esta rota cadastrada.", exception.Message);
    }
}