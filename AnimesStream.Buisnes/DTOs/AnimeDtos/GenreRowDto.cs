namespace AnimeStream.Buisnes.DTOs.AnimeDtos
{
    public class GenreRowDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<AnimeCardDto> Animes { get; set; } = new List<AnimeCardDto>();
    }
}
