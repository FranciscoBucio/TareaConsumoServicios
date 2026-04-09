namespace TMDB.v1.Dtos.Series
{
    public class SeriesResponseDto
    {
        public int Page { get; set; }
        public List<SerieDto> Results { get; set; } = new();
        public int Total_Pages { get; set; }
        public int Total_Results { get; set; }
    }
}
