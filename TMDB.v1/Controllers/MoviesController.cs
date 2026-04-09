using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMDB.v1.Services;

namespace TMDB.v1.Controllers
{
    [Route("api/movies")]
    [ApiController]
    [IgnoreAntiforgeryToken]
    public class MoviesController : ControllerBase
    {
        private readonly TmdbService _service;

        public MoviesController(TmdbService service)
        {
            _service = service;
        }

        [HttpGet("popular")]
        public async Task<IActionResult> GetPopular()
        {
            var peliculas = await _service.ObtenerPeliculasPopulares();

            if (peliculas == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener la lista de películas más populares." });

            return Ok(peliculas);
        }

        [HttpGet("top-rated")]
        public async Task<IActionResult> GetTopRated()
        {
            var peliculas = await _service.ObtenerPeliculasMejorCalificadas();

            if (peliculas == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener la lista de películas mejor calificadas." });

            return Ok(peliculas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pelicula = await _service.ObtenerDetallePelicula(id);

            if (pelicula == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener el detalle de la película." });

            return Ok(pelicula);
        }
    }
}
