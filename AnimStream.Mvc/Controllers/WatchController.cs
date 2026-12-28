using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class WatchController : BaseController
    {
        private readonly IWatchService _watchService;

        public WatchController(IWatchService watchService)
        {
            _watchService = watchService;
        }

        public async Task<IActionResult> Index(int id, bool demo = false)
        {
            var dto = await _watchService.GetAsync(id, UserId, IsAdmin);
            if (dto == null)
                return NotFound();

            dto.IsDemo = demo;
            return View(dto);
        }

        public async Task<IActionResult> Stream(int id)
        {
            if (!await _watchService.CanWatchAsync(id, UserId, IsAdmin))
                return StatusCode(403);

            var path = await _watchService.GetVideoPathAsync(id);
            if (path == null)
                return NotFound();

            var contentType = path.EndsWith(".webm") ? "video/webm" : "video/mp4";
            return PhysicalFile(path, contentType, true);
        }

        [HttpPost]
        public async Task<IActionResult> AddView(int id)
        {
            var key = "view-" + id;

            if (HttpContext.Session.GetString(key) == null)
            {
                HttpContext.Session.SetString(key, "1");
                await _watchService.AddViewAsync(id);
            }

            return Ok();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Like(int id)
        {
            if (!await _watchService.ExistsAsync(id))
                return NotFound();

            var isLiked = await _watchService.ToggleLikeAsync(id, UserId!);
            var count = await _watchService.GetLikeCountAsync(id);

            return Json(new { isLiked, count });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Progress(int id, int position, int duration)
        {
            if (!await _watchService.CanWatchAsync(id, UserId, IsAdmin) || !await _watchService.ExistsAsync(id))
                return NotFound();

            await _watchService.SaveProgressAsync(id, UserId!, position, duration);
            return Ok();
        }
    }
}
