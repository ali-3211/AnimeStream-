using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class AnimeController : BaseController
    {
        private readonly IAnimeService _animeService;

        public AnimeController(IAnimeService animeService)
        {
            _animeService = animeService;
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

        public async Task<IActionResult> Search(string? search)
        {
            return Json(await _animeService.SearchAsync(search));
        }
    }
}
