using Microsoft.EntityFrameworkCore;
using OniBusExpress.Data;
using OniBusExpress.Models.Dtos.Travel;
using OniBusExpress.Models.Entities;

namespace OniBusExpress.Services
{
    public class TravelsService
    {
        private readonly ApplicationDbContext dbContext;
        public TravelsService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<TravelResponseDto> GetAllTravels()
        {
            return dbContext.Travels
                .Include(t => t.Way)
                .Select(MapToResponse)
                .ToList();
        }

        public List<TravelResponseDto> SearchTravels(
            TravelSearchDto filters)
        {
            var query = dbContext.Travels
                .Include(t => t.Way)
                .Include(t => t.Tickets)
                .Where(t => t.IsActive)
                 .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filters.Origin))
            {
                query = query.Where(t =>
                    t.Way.Origin == filters.Origin);
            }

            if (!string.IsNullOrWhiteSpace(filters.Destination))
            {
                query = query.Where(t =>
                    t.Way.Destination == filters.Destination);
            }

            if (filters.DepartureDate.HasValue)
            {
                query = query.Where(t =>
                    DateOnly.FromDateTime(t.DepartureDate)
                    == filters.DepartureDate.Value);
            }

            return query
                .Select(MapToResponse)
                .ToList();
        }

        public Travel AddTravel(CreateTravelDto dto)
        {
            var travel = new Travel
            {
                TravelId = Guid.NewGuid(),
                WayId = dto.WayId,
                DepartureDate = dto.DepartureDate,
                Value = dto.Value,
                Seats = dto.Seats,
                IsActive = true
            };

            dbContext.Travels.Add(travel);
            dbContext.SaveChanges();

            return travel;
        }

        private static TravelResponseDto MapToResponse(
            Travel travel)
        {
            return new TravelResponseDto
            {
                TravelId = travel.TravelId,
                Origin = travel.Way.Origin,
                Destination = travel.Way.Destination,
                DepartureDate = travel.DepartureDate,
                Value = travel.Value,

                AvailableSeats =
                    travel.Seats -
                    travel.Tickets.Count(t =>
                        t.Status == Models.Enums.TicketStatus.Active)
            };
        }
    }
}