using Microsoft.AspNetCore.Mvc;
using OniBusExpress.Models.Dtos.Ticket;
using OniBusExpress.Services;

namespace OniBusExpress.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly TicketsService ticketsService;

        public TicketsController(TicketsService ticketsService)
        {
            this.ticketsService = ticketsService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TicketResponseDto>> GetAllTickets()
        {
            return Ok(ticketsService.GetAllTickets());
        }

        [HttpGet("{id:guid}")]
        public ActionResult<TicketResponseDto> GetTicketById(Guid id)
        {
            return Ok(ticketsService.GetTicketById(id));
        }

        [HttpPost]
        public ActionResult<TicketResponseDto> AddTicket(CreateTicketDto dto)
        {
            var ticket = ticketsService.AddTicket(dto);

            return CreatedAtAction(
                nameof(GetTicketById),
                new { id = ticket.TicketId },
                ticket);
        }

        [HttpPut("{id:guid}/cancel")]
        public ActionResult<TicketResponseDto> CancelTicket(Guid id)
        {
            return Ok(ticketsService.CancelTicketById(id));
        }
    }
}