using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;
using AnimeStream.Buisnes.ViewModels.SeasonVMs;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Areas.Admin.Controllers
{
    public class EpisodeController : AdminController
    {
        private const long MaxUploadSize = 1100L * 1024 * 1024;

        private readonly IEpisodeService _episodeService;

        public EpisodeController(IEpisodeService episodeService)
        {
            _episodeService = episodeService;
        }

        public async Task<IActionResult> Index(int id)
        {
            var vm = await _episodeService.GetSeasonsAsync(id);
            if (vm == null)
                return NotFound();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSeason([Bind(Prefix = "NewSeason")] SeasonFormVM vm)
        {
            if (ModelState.IsValid)
                ShowMessage(await _episodeService.CreateSeasonAsync(vm));
            else
                ShowMessage(Result.Fail(GetFirstError()));

            return RedirectToAction(nameof(Index), new { id = vm.AnimeId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSeason(int id, int animeId)
        {
            ShowMessage(await _episodeService.DeleteSeasonAsync(id));
            return RedirectToAction(nameof(Index), new { id = animeId });
        }

        public async Task<IActionResult> Create(int seasonId)
        {
            var vm = await _episodeService.GetForCreateAsync(seasonId);
            if (vm == null)
                return NotFound();

            return View(vm);
        }

        [HttpPost]
        [RequestSizeLimit(MaxUploadSize)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadSize)]
        public async Task<IActionResult> Create(EpisodeFormVM vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = GetFirstError() });

            return ShowResult(await _episodeService.CreateAsync(vm), vm.AnimeId);
        }

        public async Task<IActionResult> Update(int id)
        {
            var vm = await _episodeService.GetForUpdateAsync(id);
            if (vm == null)
                return NotFound();

            return View(vm);
        }

        [HttpPost]
        [RequestSizeLimit(MaxUploadSize)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadSize)]
        public async Task<IActionResult> Update(EpisodeFormVM vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = GetFirstError() });

            return ShowResult(await _episodeService.UpdateAsync(vm), vm.AnimeId);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int animeId)
        {
            ShowMessage(await _episodeService.DeleteAsync(id));
            return RedirectToAction(nameof(Index), new { id = animeId });
        }

        private IActionResult ShowResult(Result result, int animeId)
        {
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            ShowMessage(result);
            return Json(new { redirectUrl = Url.Action(nameof(Index), new { id = animeId }) });
        }

        private string GetFirstError()
        {
            return ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage;
        }
    }
}
