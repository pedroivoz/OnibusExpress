using Microsoft.AspNetCore.Mvc;
using OniBusExpress.Models.Dtos.Way;
using OniBusExpress.Services;

namespace OniBusExpress.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WaysController : ControllerBase
    {
        private readonly WaysService waysService;
        public WaysController(WaysService waysService)
        {
            this.waysService = waysService;
        }

        [HttpGet]
        public IActionResult GetAllWays()
        {
            return Ok(waysService.GetAllWays());
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetWayById(Guid id)
        {
            var way = waysService.GetWayById(id);
            if (way == null)
                return NotFound();

            return Ok(way);
        }

        [HttpPost]
        public IActionResult AddWay(CreateWayDto dto)
        {
            var way = waysService.AddWay(dto);

            return CreatedAtAction(
                nameof(GetWayById),
                new { id = way.WayId },
                way);
        }
    }
}