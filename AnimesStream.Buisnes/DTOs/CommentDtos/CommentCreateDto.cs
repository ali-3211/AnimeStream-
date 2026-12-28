namespace AnimeStream.Buisnes.DTOs.CommentDtos
{
    public class CommentCreateDto
    {
        public int EpisodeId { get; set; }
        public int? ParentCommentId { get; set; }
        public int? VideoSecond { get; set; }
        public string Content { get; set; } = null!;
    }
}
