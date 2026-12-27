using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.AccountVMs
{
    public class ChangePasswordVM
    {
        [Required(ErrorMessage = "Hazırkı şifrəni yaz")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = null!;

        [Required(ErrorMessage = "Yeni şifrəni yaz")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifrə 8-64 simvol olmalıdır")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "Yeni şifrəni təkrar yaz")]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifrələr eyni deyil")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
