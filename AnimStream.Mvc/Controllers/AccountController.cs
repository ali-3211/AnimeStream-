using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.DTOs.UserDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IAnimeService _animeService;

        public AccountController(IUserService userService, IAnimeService animeService)
        {
            _userService = userService;
            _animeService = animeService;
        }

        public async Task<IActionResult> Register(string? returnUrl)
        {
            if (UserId != null)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Posters = await _animeService.GetWallAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Posters = await _animeService.GetWallAsync();

            if (!ModelState.IsValid)
                return View(dto);

            var errors = await _userService.RegisterAsync(dto);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                    ModelState.AddModelError("", error);

                return View(dto);
            }

            TempData["Success"] = $"Xoş gəldin, {dto.UserName}";
            return RedirectBack(returnUrl);
        }

        public async Task<IActionResult> Login(string? returnUrl)
        {
            if (UserId != null)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Posters = await _animeService.GetWallAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Posters = await _animeService.GetWallAsync();

            if (!ModelState.IsValid)
                return View(dto);

            var result = await _userService.LoginAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message!);
                return View(dto);
            }

            return RedirectBack(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _userService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var dto = await _userService.GetProfileAsync(UserId!);
            if (dto == null)
                return NotFound();

            return View(dto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Update")] ProfileUpdateDto update)
        {
            if (ModelState.IsValid)
            {
                var result = await _userService.UpdateProfileAsync(UserId!, update);
                if (result.Success)
                {
                    ShowMessage(result);
                    return RedirectToAction(nameof(Profile));
                }

                ModelState.AddModelError("Update.Avatar", result.Message!);
            }

            var dto = await _userService.GetProfileAsync(UserId!);
            return View(nameof(Profile), dto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordDto password)
        {
            if (ModelState.IsValid)
            {
                var errors = await _userService.ChangePasswordAsync(UserId!, password);
                if (errors.Count == 0)
                {
                    TempData["Success"] = "Şifrə dəyişdirildi";
                    return RedirectToAction(nameof(Profile));
                }

                foreach (var error in errors)
                    ModelState.AddModelError("Password.CurrentPassword", error);
            }

            var dto = await _userService.GetProfileAsync(UserId!);
            return View(nameof(Profile), dto);
        }

        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View("~/Views/Home/Error.cshtml", 403);
        }

        private IActionResult RedirectBack(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}
