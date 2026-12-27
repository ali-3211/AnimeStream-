namespace AnimeStream.Buisnes.ViewModels.EpisodeVMs
{
    public class EpisodeVM
    {
        public int Id { get; set; }
        public int EpisodeNumber { get; set; }
        public int SeasonNumber { get; set; }
        public string Title { get; set; } = null!;
        public string? ThumbnailUrl { get; set; }
        public int DurationSeconds { get; set; }
        public int ViewCount { get; set; }
        public bool IsPremium { get; set; }
        public bool CanPreview { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Position { get; set; }
        public bool IsFinished { get; set; }

        public int AnimeId { get; set; }
        public string AnimeTitle { get; set; } = null!;
        public string Color { get; set; } = null!;

        public int Percent => IsFinished ? 100 : DurationSeconds > 0 ? Math.Min(100, Position * 100 / DurationSeconds) : 0;
    }
}
