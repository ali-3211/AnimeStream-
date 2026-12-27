using AnimeStream.Core.Entities.Common;

namespace AnimeStream.Core.Entities
{
    public class Comment : BaseEntity
    {
        public string Content { get; set; } = null!;
        public int? VideoSecond { get; set; }

        public int EpisodeId { get; set; }
        public Episode Episode { get; set; } = null!;

        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public int? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }

        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
