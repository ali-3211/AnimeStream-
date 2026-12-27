using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommentVMs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    [Authorize]
    public class CommentController : BaseController
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CommentCreateVM vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage });

            var comment = await _commentService.CreateAsync(vm, UserId!);
            if (comment == null)
                return BadRequest(new { message = "Bu şərhə cavab yazmaq olmur, səhifəni yenilə" });

            return PartialView("_Comment", comment);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _commentService.DeleteAsync(id, UserId!, IsAdmin);
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
