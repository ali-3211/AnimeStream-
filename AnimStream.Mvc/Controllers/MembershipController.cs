using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStream.Mvc.Controllers
{
    public class MembershipController : BaseController
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _membershipService.GetAsync(UserId));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Checkout(int planId)
        {
            var siteUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _membershipService.CreateCheckoutAsync(planId, UserId!, siteUrl);

            if (!result.Success)
            {
                ShowMessage(result);
                return RedirectToAction(nameof(Index));
            }

            return Redirect(result.Message!);
        }

        [Authorize]
        public async Task<IActionResult> Success(string? sessionId)
        {
            var result = await _membershipService.ConfirmAsync(sessionId, UserId!);
            if (!result.Success)
            {
                ShowMessage(result);
                return RedirectToAction(nameof(Index));
            }

            return View(await _membershipService.GetAsync(UserId));
        }

        public IActionResult Cancel()
        {
            TempData["Error"] = "Ödəniş ləğv edildi, kartdan pul çıxılmayıb";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Webhook()
        {
            using var reader = new StreamReader(Request.Body);
            var json = await reader.ReadToEndAsync();
            var isAccepted = await _membershipService.HandleWebhookAsync(json, Request.Headers["Stripe-Signature"]);

            return isAccepted ? Ok() : BadRequest();
        }
    }
}
