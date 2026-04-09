namespace TMDB.v1.Dtos.General
{
    public class ProductoraDto
    {
        public int Id { get; set; }
        public string? Logo_Path { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Origin_Country { get; set; } = string.Empty;
    }
}
