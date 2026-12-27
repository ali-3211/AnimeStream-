using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.CommentVMs
{
    public class CommentCreateVM
    {
        public int EpisodeId { get; set; }
        public int? ParentCommentId { get; set; }

        [Range(0, 86400, ErrorMessage = "Video vaxtı düzgün deyil")]
        public int? VideoSecond { get; set; }

        [Required(ErrorMessage = "Şərh boş ola bilməz")]
        [StringLength(1000, ErrorMessage = "Şərh ən çox 1000 simvol ola bilər")]
        public string Content { get; set; } = null!;
    }
}
