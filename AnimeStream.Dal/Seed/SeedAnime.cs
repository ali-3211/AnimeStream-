namespace AnimeStream.Dal.Seed
{
    public class SeedAnime
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Year { get; set; }
        public double Rating { get; set; }
        public int Views { get; set; }
        public bool IsOngoing { get; set; }
        public bool IsFeatured { get; set; }
        public string Studio { get; set; } = null!;
        public string[] Genres { get; set; } = null!;
        public string Color { get; set; } = null!;
        public string Poster { get; set; } = null!;
        public string Banner { get; set; } = null!;
        public string? TrailerId { get; set; }
        public string[][] Episodes { get; set; } = null!;
    }
}
