using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.AccountVMs
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Ad və soyadı yaz")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad və soyad 3-100 simvol olmalıdır")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "İstifadəçi adını yaz")]
        [RegularExpression("^[a-zA-Z0-9_.]{3,20}$", ErrorMessage = "3-20 simvol: ingilis hərfləri, rəqəm, nöqtə və alt xətt")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Email yaz")]
        [EmailAddress(ErrorMessage = "Email düzgün deyil")]
        [StringLength(200, ErrorMessage = "Email çox uzundur")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifrə yaz")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifrə 8-64 simvol olmalıdır")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Şifrəni təkrar yaz")]
        [Compare(nameof(Password), ErrorMessage = "Şifrələr eyni deyil")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
