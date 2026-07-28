using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Way;
using OniBusExpress.Models.Entities;

namespace OniBusExpress.Services
{
    public class WaysService
    {
        private readonly ApplicationDbContext dbContext;
        public WaysService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public List<Way> GetAllWays()
        {
            return dbContext.Ways
                .ToList();
        }

        public Way? GetWayById(Guid id)
        {
            return dbContext.Ways
                .FirstOrDefault(w => w.WayId == id);
        }

        public Way AddWay(CreateWayDto dto)
        {
            dto.Origin = dto.Origin.Trim();
            dto.Destination = dto.Destination.Trim();

            if (ExistsWay(dto.Origin, dto.Destination))
            {
                throw new BusinessException(
                    "Já existe esta rota cadastrada.");
            }
            var way = new Way
            {
                WayId = Guid.NewGuid(),
                Origin = dto.Origin,
                Destination = dto.Destination,
                Duration = dto.Duration
            };

            dbContext.Ways.Add(way);
            dbContext.SaveChanges();


            return way;
        }

        private bool ExistsWay(string origin, string destination)
        {
            return dbContext.Ways.Any(w =>
                w.Origin == origin &&
                w.Destination == destination);
        }
    }
}