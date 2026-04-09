namespace TMDB.v1.Dtos.Movies
{
    public class PeliculasResponseDto
    {
        public int Page { get; set; }
        public List<PeliculaDto> Results { get; set; } = new();
        public int Total_Pages { get; set; }
        public int Total_Results { get; set; }
    }
}
