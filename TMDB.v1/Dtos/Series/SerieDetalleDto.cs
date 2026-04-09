using TMDB.v1.Dtos.General;

namespace TMDB.v1.Dtos.Series
{
    public class SerieDetalleDto
    {
        public bool Adult { get; set; }
        public string? Backdrop_Path { get; set; }
        public List<CreadorDto> Created_By { get; set; } = new();
        public List<int> Episode_Run_Time { get; set; } = new();
        public string? First_Air_Date { get; set; }
        public List<GeneroDto> Genres { get; set; } = new();
        public string? Homepage { get; set; }
        public int Id { get; set; }
        public bool In_Production { get; set; }
        public List<string> Languages { get; set; } = new();
        public string? Last_Air_Date { get; set; }
        public EpisodioDto? Last_Episode_To_Air { get; set; }
        public string Name { get; set; } = string.Empty;
        public EpisodioDto? Next_Episode_To_Air { get; set; }
        public List<NetworkDto> Networks { get; set; } = new();
        public int Number_Of_Episodes { get; set; }
        public int Number_Of_Seasons { get; set; }
        public List<string> Origin_Country { get; set; } = new();
        public string Original_Language { get; set; } = string.Empty;
        public string Original_Name { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public double Popularity { get; set; }
        public string? Poster_Path { get; set; }
        public List<ProductoraDto> Production_Companies { get; set; } = new();
        public List<PaisDto> Production_Countries { get; set; } = new();
        public List<TemporadaDto> Seasons { get; set; } = new();
        public List<IdiomaDto> Spoken_Languages { get; set; } = new();
        public string? Status { get; set; }
        public string? Tagline { get; set; }
        public string? Type { get; set; }
        public double Vote_Average { get; set; }
        public int Vote_Count { get; set; }
    }
}
