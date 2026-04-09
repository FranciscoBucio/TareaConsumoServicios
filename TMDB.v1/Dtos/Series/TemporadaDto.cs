namespace TMDB.v1.Dtos.Series
{
    public class TemporadaDto
    {
        public string? Air_Date { get; set; }
        public int Episode_Count { get; set; }
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public string? Poster_Path { get; set; }
        public int Season_Number { get; set; }
        public double Vote_Average { get; set; }
    }
}
