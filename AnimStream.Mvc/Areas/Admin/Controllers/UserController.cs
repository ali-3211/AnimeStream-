using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Areas.Admin.Controllers
{
    public class UserController : AdminController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            ViewBag.Search = search;
            ViewBag.CurrentUserId = UserId;
            return View(await _userService.GetAllAsync(search, page));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, UserRole role, string? search, int page = 1)
        {
            ShowMessage(await _userService.ChangeRoleAsync(id, role, UserId!));
            return RedirectToAction(nameof(Index), new { search, page });
        }

        [HttpPost]
        public async Task<IActionResult> ChangeBan(string id, bool isBanned, string? search, int page = 1)
        {
            ShowMessage(await _userService.ChangeBanAsync(id, isBanned, UserId!));
            return RedirectToAction(nameof(Index), new { search, page });
        }
    }
}
