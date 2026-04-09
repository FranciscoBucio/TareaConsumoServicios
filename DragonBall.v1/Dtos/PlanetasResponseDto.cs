namespace DragonBall.v1.Dtos
{
    public class PlanetasResponseDto
    {
        public List<PlanetaDto> Items { get; set; } = new();
        public MetaDto Meta { get; set; } = new();
        public LinksDto Links { get; set; } = new();
    }
}
