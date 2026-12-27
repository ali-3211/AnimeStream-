using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.AccountVMs
{
    public class ProfileUpdateVM
    {
        [Required(ErrorMessage = "Ad və soyadı yaz")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad və soyad 3-100 simvol olmalıdır")]
        public string FullName { get; set; } = null!;

        public IFormFile? Avatar { get; set; }
    }
}
