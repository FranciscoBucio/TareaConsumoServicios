using DragonBall.v1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DragonBall.v1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanetasController : ControllerBase
    {
        private readonly DragonBallService _service;

        public PlanetasController(DragonBallService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetPlanetas()
        {
            var planetas = await _service.ObtenerPlanetas();
            if (planetas == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener la lista de planetas." });

            return Ok(planetas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlaneta(int id)
        {
            var planeta = await _service.ObtenerPlanetaPorId(id);

            if (planeta == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener el planeta." });

            return Ok(planeta);
        }
    }
}
