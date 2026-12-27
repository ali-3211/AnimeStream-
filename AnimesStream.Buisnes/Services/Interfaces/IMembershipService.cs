using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.MembershipVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<MembershipVM> GetAsync(string? userId);
        Task<Result> CreateCheckoutAsync(int planId, string userId, string siteUrl);
        Task<Result> ConfirmAsync(string? sessionId, string userId);
        Task<bool> HandleWebhookAsync(string json, string? signature);
    }
}
