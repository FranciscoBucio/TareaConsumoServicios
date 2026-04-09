namespace TMDB.v1.Dtos.Movies
{
    public class PeliculaDto
    {
        public int Id { get; set; }
        public bool Adult { get; set; }
        public string? Backdrop_Path { get; set; }
        public List<int> Genre_Ids { get; set; } = new();
        public string Original_Language { get; set; } = string.Empty;
        public string Original_Title { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public double Popularity { get; set; }
        public string? Poster_Path { get; set; }
        public string? Release_Date { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Video { get; set; }
        public double Vote_Average { get; set; }
        public int Vote_Count { get; set; }
    }
}
