namespace TMDB.v1.Dtos.Series
{
    public class CreadorDto
    {
        public int Id { get; set; }
        public string Credit_Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string? Profile_Path { get; set; }
    }
}
