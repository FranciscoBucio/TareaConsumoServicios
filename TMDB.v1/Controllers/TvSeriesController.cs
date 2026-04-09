using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMDB.v1.Services;

namespace TMDB.v1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [IgnoreAntiforgeryToken]
    public class TvSeriesController : ControllerBase
    {
        private readonly TmdbService _service;

        public TvSeriesController(TmdbService service)
        {
            _service = service;
        }

        [HttpGet("popular")]
        public async Task<IActionResult> GetPopular()
        {
            var series = await _service.ObtenerSeriesPopulares();

            if (series == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener la lista de series populares." });

            return Ok(series);
        }

        [HttpGet("top-rated")]
        public async Task<IActionResult> GetTopRated()
        {
            var series = await _service.ObtenerSeriesMejorCalificadas();

            if (series == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener la lista de series mejor calificadas." });

            return Ok(series);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var serie = await _service.ObtenerDetalleSerie(id);

            if (serie == null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "No se pudo obtener el detalle de la serie." });

            return Ok(serie);
        }
    }
}
