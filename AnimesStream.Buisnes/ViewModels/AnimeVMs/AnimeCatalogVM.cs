using AnimeStream.Buisnes.ViewModels.CommonVMs;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AnimeCatalogVM
    {
        public AnimeFilterVM Filter { get; set; } = new AnimeFilterVM();
        public PaginatedVM<AnimeCardVM> Animes { get; set; } = new PaginatedVM<AnimeCardVM>();
        public List<NameListVM> Genres { get; set; } = new List<NameListVM>();
    }
}
