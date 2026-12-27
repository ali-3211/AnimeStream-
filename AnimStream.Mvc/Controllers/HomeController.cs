using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IAnimeService _animeService;

        public HomeController(IAnimeService animeService)
        {
            _animeService = animeService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _animeService.GetHomeAsync(UserId));
        }

        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int code = 500)
        {
            return View(code);
        }
    }
}
