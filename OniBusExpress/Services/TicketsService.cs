using Microsoft.EntityFrameworkCore;
using OniBusExpress.Data;
using OniBusExpress.Exceptions;
using OniBusExpress.Models.Dtos.Ticket;
using OniBusExpress.Models.Entities;
using OniBusExpress.Models.Enums;

namespace OniBusExpress.Services
{
    public class TicketsService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly PassengerService passengerService;

        private const int TicketLetters = 3;
        private const int TicketMinNumber = 10000;
        private const int TicketMaxNumber = 99999;

        public TicketsService(
            ApplicationDbContext dbContext,
            PassengerService passengerService)
        {
            this.dbContext = dbContext;
            this.passengerService = passengerService;
        }

        public List<TicketResponseDto> GetAllTickets()
        {
            var tickets = dbContext.Tickets
                .Include(t => t.Passenger)
                .Include(t => t.Travel)
                    .ThenInclude(t => t.Way)
                .ToList();

            return tickets.Select(MapToResponse).ToList();
        }

        public TicketResponseDto GetTicketById(Guid id)
        {
            var ticket = GetTicket(id);

            return MapToResponse(ticket);
        }

        public TicketResponseDto AddTicket(CreateTicketDto dto)
        {
            var travel = GetTravel(dto.TravelId);

            ValidateTravel(travel);
            ValidateSeat(travel, dto.SeatNumber);

            var passenger = passengerService.GetOrCreatePassenger(dto);
            //Separar posteriormente o método

            var ticket = CreateTicket(
                travel,
                passenger,
                dto);

            dbContext.Tickets.Add(ticket);
            dbContext.SaveChanges();

            ticket = GetTicket(ticket.TicketId);

            return MapToResponse(ticket);
        }

        public TicketResponseDto CancelTicketById(Guid id)
        {
            var ticket = GetTicket(id);
            ValidateCancellation(ticket);

            ticket.Status = TicketStatus.Cancelled;

            dbContext.SaveChanges();

            return MapToResponse(ticket);
        }


        // =============================================================================

        private Travel GetTravel(Guid travelId)
        {
            var travel = dbContext.Travels
                .Include(t => t.Tickets)
                .FirstOrDefault(t => t.TravelId == travelId);

            if (travel == null)
                throw new NotFoundException("Viagem não encontrada.");

            return travel;
        }

        private Ticket GetTicket(Guid ticketId)
        {
            var ticket = dbContext.Tickets
                .Include(t => t.Passenger)
                .Include(t => t.Travel)
                    .ThenInclude(t => t.Way)
                .FirstOrDefault(t => t.TicketId == ticketId);

            if (ticket == null)
                throw new NotFoundException("Passagem não encontrada.");

            return ticket;
        }

        private void ValidateTravel(Travel travel)
        {
            if (!travel.IsActive)
                throw new NotFoundException("Viagem indisponível.");

            if (travel.DepartureDate <= DateTime.Now)
                throw new NotFoundException("Não é possível reservar uma viagem já realizada.");
        }

        private void ValidateSeat(Travel travel, int seatNumber)
        {
            if (seatNumber < 1 || seatNumber > travel.Seats)
                throw new BusinessException("Assento inválido.");

            bool occupied = travel.Tickets.Any(t =>
                t.SeatNumber == seatNumber &&
                t.Status == TicketStatus.Active);

            if (occupied)
                throw new BusinessException("Assento já ocupado.");
        }

        private void ValidateCancellation(Ticket ticket)
        {
            if (ticket.Status == TicketStatus.Cancelled)
                throw new BusinessException("Esta passagem já foi cancelada.");

            if (ticket.Travel.DepartureDate <= DateTime.Now.AddHours(2))
                throw new BusinessException("O cancelamento só é permitido até 2 horas antes da partida.");
        }

        private Ticket CreateTicket(
            Travel travel,
            Passenger passenger,
            CreateTicketDto dto)
        {
            return new Ticket
            {
                TicketId = Guid.NewGuid(),
                TravelId = travel.TravelId,
                PassengerId = passenger.PassengerId,
                SeatNumber = dto.SeatNumber,
                Status = TicketStatus.Active,
                TicketNumber = GenerateTicketCode()
            };
        }

        private TicketResponseDto MapToResponse(Ticket ticket)
        {
            return new TicketResponseDto
            {
                TicketId = ticket.TicketId,
                TicketNumber = ticket.TicketNumber,

                PassengerName = ticket.Passenger.Name,
                PassengerCpf = ticket.Passenger.Cpf,
                PassengerEmail = ticket.Passenger.Email,

                Origin = ticket.Travel.Way.Origin,
                Destination = ticket.Travel.Way.Destination,
                DepartureDate = ticket.Travel.DepartureDate,

                SeatNumber = ticket.SeatNumber,
                PurchaseDate = ticket.PurchaseDate,
                Status = ticket.Status
            };
        }

        private string GenerateTicketCode()
        {
            string code;

            do
            {
                var letters = GenerateLetters();
                var numbers = Random.Shared.Next(10000, 99999);

                code = $"{letters}-{numbers}";

            } while (dbContext.Tickets.Any(t => t.TicketNumber == code));

            return code;
        }


        private string GenerateLetters()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            return new string(
                Enumerable.Range(0, 3)
                    .Select(_ => chars[Random.Shared.Next(chars.Length)])
                    .ToArray()
            );
        }
    }
}