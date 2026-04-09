using System.Text.Json;
using TMDB.v1.Dtos.Movies;
using TMDB.v1.Dtos.Series;

namespace TMDB.v1.Services
{
    public class TmdbService
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "https://api.themoviedb.org/3";
        private readonly string _apiKey;

        public TmdbService(IConfiguration configuration)
        {
            _apiKey = configuration["TMDB:ApiKey"]!;
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("accept", "application/json");
        }

        public async Task<PeliculasResponseDto?> ObtenerPeliculasPopulares()
        {
            try
            {
                var url = $"{BaseUrl}/movie/popular?api_key={_apiKey}&language=es-MX";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PeliculasResponseDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<PeliculasResponseDto?> ObtenerPeliculasMejorCalificadas()
        {
            try
            {
                var url = $"{BaseUrl}/movie/top_rated?api_key={_apiKey}&language=es-MX";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PeliculasResponseDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<PeliculaDetalleDto?> ObtenerDetallePelicula(int id)
        {
            try
            {
                var url = $"{BaseUrl}/movie/{id}?api_key={_apiKey}&language=es-MX";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PeliculaDetalleDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }


        // Series
        public async Task<SeriesResponseDto?> ObtenerSeriesPopulares()
        {
            try
            {
                var url = $"{BaseUrl}/tv/popular?api_key={_apiKey}&language=es-MX";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<SeriesResponseDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<SeriesResponseDto?> ObtenerSeriesMejorCalificadas()
        {
            try
            {
                var url = $"{BaseUrl}/tv/top_rated?api_key={_apiKey}&language=es-MX";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<SeriesResponseDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<SerieDetalleDto?> ObtenerDetalleSerie(int id)
        {
            try
            {
                var url = $"{BaseUrl}/tv/{id}?api_key={_apiKey}&language=es-MX";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<SerieDetalleDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }
    }
}
