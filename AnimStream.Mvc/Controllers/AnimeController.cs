using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class AnimeController : BaseController
    {
        private readonly IAnimeService _animeService;
        private readonly IEpisodeService _episodeService;

        public AnimeController(IAnimeService animeService, IEpisodeService episodeService)
        {
            _animeService = animeService;
            _episodeService = episodeService;
        }

        public async Task<IActionResult> Index(AnimeFilterVM filter)
        {
            return View(await _animeService.GetCatalogAsync(filter));
        }

        public async Task<IActionResult> Details(int id)
        {
            var vm = await _animeService.GetDetailsAsync(id, UserId);
            if (vm == null)
                return NotFound();

            return View(vm);
        }

        public async Task<IActionResult> Calendar()
        {
            return View(await _episodeService.GetCalendarAsync());
        }

        public async Task<IActionResult> Search(string? search)
        {
            return Json(await _animeService.SearchAsync(search));
        }

        public async Task<IActionResult> Random(int? exceptId)
        {
            var anime = await _animeService.GetRandomAsync(exceptId);
            if (anime == null)
                return NotFound();

            return Json(anime);
        }
    }
}
