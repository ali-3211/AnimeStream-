using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Areas.Admin.Controllers
{
    public class AnimeController : AdminController
    {
        private readonly IAnimeService _animeService;
        private readonly IGenreService _genreService;
        private readonly IStudioService _studioService;
        private readonly IAniListService _aniListService;

        public AnimeController(IAnimeService animeService, IGenreService genreService, IStudioService studioService, IAniListService aniListService)
        {
            _animeService = animeService;
            _genreService = genreService;
            _studioService = studioService;
            _aniListService = aniListService;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            ViewBag.Search = search;
            return View(await _animeService.GetListAsync(search, page));
        }

        public async Task<IActionResult> Find(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return Json(new List<AniListVM>());

            var animes = await _aniListService.SearchAsync(search.Trim());
            if (animes == null)
                return StatusCode(502, new { message = "AniList cavab vermir, bir az sonra yoxla" });

            return Json(animes);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new AnimeFormVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(AnimeFormVM vm)
        {
            if (ModelState.IsValid)
            {
                var result = await _animeService.CreateAsync(vm);
                if (result.Success)
                {
                    ShowMessage(result);
                    return RedirectToAction("Index", "Episode", new { id = vm.Id });
                }

                ModelState.AddModelError("", result.Message!);
            }

            await LoadListsAsync();
            return View(vm);
        }

        public async Task<IActionResult> Update(int id)
        {
            var vm = await _animeService.GetForUpdateAsync(id);
            if (vm == null)
                return NotFound();

            await LoadListsAsync();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(AnimeFormVM vm)
        {
            var current = await _animeService.GetForUpdateAsync(vm.Id);
            if (current == null)
                return NotFound();

            vm.PosterUrl = current.PosterUrl;
            vm.BannerUrl = current.BannerUrl;

            if (ModelState.IsValid)
            {
                var result = await _animeService.UpdateAsync(vm);
                if (result.Success)
                {
                    ShowMessage(result);
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", result.Message!);
            }

            await LoadListsAsync();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            ShowMessage(await _animeService.DeleteAsync(id));
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadListsAsync()
        {
            ViewBag.Genres = await _genreService.GetAllAsync();
            ViewBag.Studios = await _studioService.GetAllAsync();
        }
    }
}
