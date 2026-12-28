using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.DTOs.AnimeDtos;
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
                return Json(new List<AniListDto>());

            var animes = await _aniListService.SearchAsync(search.Trim());
            if (animes == null)
                return StatusCode(502, new { message = "AniList cavab vermir, bir az sonra yoxla" });

            return Json(animes);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new AnimeFormDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(AnimeFormDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _animeService.CreateAsync(dto);
                if (result.Success)
                {
                    ShowMessage(result);
                    return RedirectToAction("Index", "Episode", new { id = dto.Id });
                }

                ModelState.AddModelError("", result.Message!);
            }

            await LoadListsAsync();
            return View(dto);
        }

        public async Task<IActionResult> Update(int id)
        {
            var dto = await _animeService.GetForUpdateAsync(id);
            if (dto == null)
                return NotFound();

            await LoadListsAsync();
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Update(AnimeFormDto dto)
        {
            var current = await _animeService.GetForUpdateAsync(dto.Id);
            if (current == null)
                return NotFound();

            dto.PosterUrl = current.PosterUrl;
            dto.BannerUrl = current.BannerUrl;

            if (ModelState.IsValid)
            {
                var result = await _animeService.UpdateAsync(dto);
                if (result.Success)
                {
                    ShowMessage(result);
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", result.Message!);
            }

            await LoadListsAsync();
            return View(dto);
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
