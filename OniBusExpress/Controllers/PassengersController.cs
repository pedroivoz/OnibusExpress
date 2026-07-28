using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OniBusExpress.Data;
using OniBusExpress.Models.Dtos.Passengers;
using OniBusExpress.Models.Entities;
using OniBusExpress.Services;

namespace OniBusExpress.Controllers
{

    // localhost:xxxx/api/passengers
    [Route("api/[controller]")]
    [ApiController]
    public class PassengersController : ControllerBase
    {
        private readonly PassengerService passengerService;
        public PassengersController(PassengerService passengerService)
        {
            this.passengerService = passengerService;
        }

        [HttpGet]
        public IActionResult GetAllPassengers()
        {
            return Ok(passengerService.GetAllPassengers());
        }

        [HttpGet("{id}")]
        public IActionResult GetPassengersById(Guid id)
        {
            return Ok(passengerService.GetPassengerById(id));
        }

        [HttpPost]
        public IActionResult AddPassenger(AddPassengerDto passengerDto)
        {
            var passenger = passengerService.PassengerAdd(passengerDto);

            return Ok(passenger);

        }
    }
}
