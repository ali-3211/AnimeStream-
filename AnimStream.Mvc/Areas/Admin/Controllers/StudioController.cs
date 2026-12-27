using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Areas.Admin.Controllers
{
    public class StudioController : AdminController
    {
        private readonly IStudioService _studioService;

        public StudioController(IStudioService studioService)
        {
            _studioService = studioService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Title = "Studiyalar";
            ViewBag.NewText = "Yeni studiya";
            return View("~/Areas/Admin/Views/Shared/Names.cshtml", await _studioService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(NameFormVM vm)
        {
            if (ModelState.IsValid)
                ShowMessage(await _studioService.CreateAsync(vm));
            else
                ShowMessage(Result.Fail("Ad 2-50 simvol olmalıdır"));

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Update(NameFormVM vm)
        {
            if (ModelState.IsValid)
                ShowMessage(await _studioService.UpdateAsync(vm));
            else
                ShowMessage(Result.Fail("Ad 2-50 simvol olmalıdır"));

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            ShowMessage(await _studioService.DeleteAsync(id));
            return RedirectToAction(nameof(Index));
        }
    }
}
