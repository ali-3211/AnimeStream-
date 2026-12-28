namespace AnimeStream.Buisnes.DTOs.UserDtos
{
    public class LoginDto
    {
        public string UserNameOrEmail { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool RememberMe { get; set; }
    }
}
