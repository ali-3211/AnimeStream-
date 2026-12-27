namespace AnimeStream.Buisnes.ViewModels.CommentVMs
{
    public class CommentVM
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
        public List<CommentVM> Replies { get; set; } = new List<CommentVM>();
    }
}
