using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _homeService.GetAsync(UserId));
        }

        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int code = 500)
        {
            return View(code);
        }
    }
}
