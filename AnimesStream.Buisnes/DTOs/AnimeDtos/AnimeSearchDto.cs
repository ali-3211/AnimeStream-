namespace AnimeStream.Buisnes.DTOs.AnimeDtos
{
    public class AnimeSearchDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public int ReleaseYear { get; set; }
    }
}
