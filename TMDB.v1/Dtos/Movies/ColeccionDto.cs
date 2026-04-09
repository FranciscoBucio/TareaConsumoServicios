namespace TMDB.v1.Dtos.Movies
{
    public class ColeccionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Poster_Path { get; set; }
        public string? Backdrop_Path { get; set; }
    }
}
