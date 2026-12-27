using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    [Authorize]
    public class FavoriteController : BaseController
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _favoriteService.GetAllAsync(UserId!));
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int id)
        {
            var isFavorite = await _favoriteService.ToggleAsync(id, UserId!);
            if (isFavorite == null)
                return NotFound();

            return Json(new { isFavorite });
        }
    }
}
