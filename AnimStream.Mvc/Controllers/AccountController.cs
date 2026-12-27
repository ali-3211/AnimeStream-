using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AccountVMs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IAccountService _accountService;
        private readonly IAnimeService _animeService;

        public AccountController(IAccountService accountService, IAnimeService animeService)
        {
            _accountService = accountService;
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
        public async Task<IActionResult> Register(RegisterVM vm, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Posters = await _animeService.GetWallAsync();

            if (!ModelState.IsValid)
                return View(vm);

            var errors = await _accountService.RegisterAsync(vm);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                    ModelState.AddModelError("", error);

                return View(vm);
            }

            TempData["Success"] = $"Xoş gəldin, {vm.UserName}";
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
        public async Task<IActionResult> Login(LoginVM vm, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Posters = await _animeService.GetWallAsync();

            if (!ModelState.IsValid)
                return View(vm);

            var result = await _accountService.LoginAsync(vm);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message!);
                return View(vm);
            }

            return RedirectBack(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var vm = await _accountService.GetProfileAsync(UserId!);
            if (vm == null)
                return NotFound();

            return View(vm);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Update")] ProfileUpdateVM update)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountService.UpdateProfileAsync(UserId!, update);
                if (result.Success)
                {
                    ShowMessage(result);
                    return RedirectToAction(nameof(Profile));
                }

                ModelState.AddModelError("Update.Avatar", result.Message!);
            }

            var vm = await _accountService.GetProfileAsync(UserId!);
            return View(nameof(Profile), vm);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordVM password)
        {
            if (ModelState.IsValid)
            {
                var errors = await _accountService.ChangePasswordAsync(UserId!, password);
                if (errors.Count == 0)
                {
                    TempData["Success"] = "Şifrə dəyişdirildi";
                    return RedirectToAction(nameof(Profile));
                }

                foreach (var error in errors)
                    ModelState.AddModelError("Password.CurrentPassword", error);
            }

            var vm = await _accountService.GetProfileAsync(UserId!);
            return View(nameof(Profile), vm);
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
