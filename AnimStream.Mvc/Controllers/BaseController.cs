using AnimeStream.Buisnes.Helpers;
using AnimeStream.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnimeStream.Mvc.Controllers
{
    public abstract class BaseController : Controller
    {
        protected string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        protected bool IsAdmin => User.IsInRole(nameof(UserRole.Admin));
        protected bool IsAjax => Request.Headers.XRequestedWith == "XMLHttpRequest";

        protected void ShowMessage(Result result)
        {
            TempData[result.Success ? "Success" : "Error"] = result.Message;
        }
    }
}
