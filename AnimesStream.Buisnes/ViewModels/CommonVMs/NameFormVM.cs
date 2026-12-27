using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.CommonVMs
{
    public class NameFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad boş ola bilməz")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2-50 simvol olmalıdır")]
        public string Name { get; set; } = null!;
    }
}
