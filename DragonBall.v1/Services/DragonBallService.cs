using DragonBall.v1.Dtos;
using System.Text.Json;

namespace DragonBall.v1.Services
{
    public class DragonBallService
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "https://dragonball-api.com/api";

        public DragonBallService()
        {
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("accept", "application/json");
        }

        public async Task<PersonajesResponseDto?> ObtenerPersonajes()
        {
            try
            {
                var url = $"{BaseUrl}/characters?limit=100";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PersonajesResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<PersonajeDto?> ObtenerPersonajePorId(int id)
        {
            try
            {
                var url = $"{BaseUrl}/characters/{id}";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PersonajeDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<PlanetasResponseDto?> ObtenerPlanetas()
        {
            try
            {
                var url = $"{BaseUrl}/planets?limit=100";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PlanetasResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (JsonException) { return null; }
            catch (Exception) { return null; }
        }

        public async Task<PlanetaDto?> ObtenerPlanetaPorId(int id)
        {
            try
            {
                var url = $"{BaseUrl}/planets/{id}";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PlanetaDto>(json,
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
