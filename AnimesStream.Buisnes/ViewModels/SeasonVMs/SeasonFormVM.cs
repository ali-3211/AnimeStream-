using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.SeasonVMs
{
    public class SeasonFormVM
    {
        public int AnimeId { get; set; }

        [Range(1, 100, ErrorMessage = "Sezon nömrəsi 1-100 arası olmalıdır")]
        public int SeasonNumber { get; set; } = 1;

        [StringLength(150, ErrorMessage = "Ad ən çox 150 simvol ola bilər")]
        public string? Title { get; set; }
    }
}
