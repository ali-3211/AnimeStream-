namespace AnimeStream.Buisnes.DTOs.CommentDtos
{
    public class CommentDto
    {
        public int Id { get; set; }
        public int? ParentCommentId { get; set; }
        public string Content { get; set; } = null!;
        public int? VideoSecond { get; set; }
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanDelete { get; set; }
        public List<CommentDto> Replies { get; set; } = new List<CommentDto>();
    }
}
