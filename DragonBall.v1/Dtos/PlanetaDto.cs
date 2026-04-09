namespace DragonBall.v1.Dtos
{
    public class PlanetaDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsDestroyed { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public List<PersonajeDto> Characters { get; set; } = new();
    }
}
