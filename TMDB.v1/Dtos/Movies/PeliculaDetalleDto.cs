using TMDB.v1.Dtos.General;

namespace TMDB.v1.Dtos.Movies
{
    public class PeliculaDetalleDto
    {
        public int Id { get; set; }
        public bool Adult { get; set; }
        public string? Backdrop_Path { get; set; }
        public ColeccionDto? Belongs_To_Collection { get; set; }
        public int Budget { get; set; }
        public List<GeneroDto> Genres { get; set; } = new();
        public string? Homepage { get; set; }
        public string? Imdb_Id { get; set; }
        public List<string> Origin_Country { get; set; } = new();
        public string Original_Language { get; set; } = string.Empty;
        public string Original_Title { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public double Popularity { get; set; }
        public string? Poster_Path { get; set; }
        public List<ProductoraDto> Production_Companies { get; set; } = new();
        public List<PaisDto> Production_Countries { get; set; } = new();
        public string? Release_Date { get; set; }
        public int Revenue { get; set; }
        public int Runtime { get; set; }
        public List<IdiomaDto> Spoken_Languages { get; set; } = new();
        public string? Status { get; set; }
        public string? Tagline { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Video { get; set; }
        public double Vote_Average { get; set; }
        public int Vote_Count { get; set; }
    }
}
