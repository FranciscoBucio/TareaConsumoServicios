namespace TMDB.v1.Dtos.Series
{
    public class SerieDto
    {
        public string? Backdrop_Path { get; set; }
        public string? First_Air_Date { get; set; }
        public List<int> Genre_Ids { get; set; } = new();
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> Origin_Country { get; set; } = new();
        public string Original_Language { get; set; } = string.Empty;
        public string Original_Name { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public double Popularity { get; set; }
        public string? Poster_Path { get; set; }
        public double Vote_Average { get; set; }
        public int Vote_Count { get; set; }
    }
}
