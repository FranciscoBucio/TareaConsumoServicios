using DragonBall.v1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DragonBall.v1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [IgnoreAntiforgeryToken]
    public class PersonajesController : ControllerBase
    {
        private readonly DragonBallService _service;

        public PersonajesController(DragonBallService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var personajes = await _service.ObtenerPersonajes();
            if (personajes == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener la lista de personajes." });

            return Ok(personajes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var personaje = await _service.ObtenerPersonajePorId(id);
            if (personaje == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener el personaje." });

            return Ok(personaje);
        }
    }
}
