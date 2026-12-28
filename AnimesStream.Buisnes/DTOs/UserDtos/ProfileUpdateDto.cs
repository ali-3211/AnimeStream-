using Microsoft.AspNetCore.Http;

namespace AnimeStream.Buisnes.DTOs.UserDtos
{
    public class ProfileUpdateDto
    {
        public string FullName { get; set; } = null!;
        public IFormFile? Avatar { get; set; }
    }
}
