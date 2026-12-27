using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.AccountVMs
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Email və ya istifadəçi adını yaz")]
        public string UserNameOrEmail { get; set; } = null!;

        [Required(ErrorMessage = "Şifrəni yaz")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
