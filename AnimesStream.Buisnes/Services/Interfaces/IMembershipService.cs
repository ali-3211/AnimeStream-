using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.DTOs.MembershipDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<MembershipDto> GetAsync(string? userId);
        Task<Result> CreateCheckoutAsync(int planId, string userId, string siteUrl);
        Task<Result> ConfirmAsync(string? sessionId, string userId);
        Task<bool> HandleWebhookAsync(string json, string? signature);
    }
}
