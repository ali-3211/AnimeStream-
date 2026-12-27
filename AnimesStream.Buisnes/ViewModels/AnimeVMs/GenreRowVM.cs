namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class GenreRowVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<AnimeCardVM> Animes { get; set; } = new List<AnimeCardVM>();
    }
}
