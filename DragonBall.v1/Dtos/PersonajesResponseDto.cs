namespace DragonBall.v1.Dtos
{
    public class PersonajesResponseDto
    {
        public List<PersonajeDto> Items { get; set; } = new();
        public MetaDto Meta { get; set; } = new();
        public LinksDto Links { get; set; } = new();
    }
}
