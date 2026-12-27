using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Areas.Admin.Controllers
{
    public class GenreController : AdminController
    {
        private readonly IGenreService _genreService;

        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Title = "Janrlar";
            ViewBag.NewText = "Yeni janr";
            return View("~/Areas/Admin/Views/Shared/Names.cshtml", await _genreService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(NameFormVM vm)
        {
            if (ModelState.IsValid)
                ShowMessage(await _genreService.CreateAsync(vm));
            else
                ShowMessage(Result.Fail("Ad 2-50 simvol olmalıdır"));

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Update(NameFormVM vm)
        {
            if (ModelState.IsValid)
                ShowMessage(await _genreService.UpdateAsync(vm));
            else
                ShowMessage(Result.Fail("Ad 2-50 simvol olmalıdır"));

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            ShowMessage(await _genreService.DeleteAsync(id));
            return RedirectToAction(nameof(Index));
        }
    }
}
