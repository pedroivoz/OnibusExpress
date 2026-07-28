using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OniBusExpress.Models.Dtos;
using OniBusExpress.Models.Dtos.Travel;
using OniBusExpress.Models.Entities;
using OniBusExpress.Services;

namespace OniBusExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TravelsController : ControllerBase
    {
        private readonly TravelsService travelService;
        public TravelsController(TravelsService travelService)
        {
            this.travelService = travelService;
        }

        [HttpGet]
        public IActionResult GetAllTravels()
        {
            return Ok(travelService.GetAllTravels());
        }

        [HttpPost]
        public IActionResult AddTravel(CreateTravelDto dto)
        {
            var travel = travelService.AddTravel(dto);
            return Ok(travel);
        }


        [HttpGet("search")]
        public IActionResult SearchTravels(
            [FromQuery] TravelSearchDto filters)
        {
            return Ok(travelService.SearchTravels(filters));
        }
    }
}
