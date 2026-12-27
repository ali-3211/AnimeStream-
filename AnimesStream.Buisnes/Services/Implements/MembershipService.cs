using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.MembershipVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using Stripe.Checkout;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class MembershipService : IMembershipService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<MembershipService> _logger;

        public MembershipService(AppDbContext context, IConfiguration configuration, ILogger<MembershipService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<MembershipVM> GetAsync(string? userId)
        {
            return new MembershipVM
            {
                Plans = await _context.MembershipPlans
                    .Where(x => !x.IsDeleted)
                    .OrderBy(x => x.DurationDays)
                    .Select(x => new PlanVM
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Description = x.Description,
                        Price = x.Price,
                        DurationDays = x.DurationDays
                    })
                    .ToListAsync(),
                PremiumUntil = await _context.Users
                    .Where(x => x.Id == userId)
                    .Select(x => x.PremiumUntil)
                    .FirstOrDefaultAsync()
            };
        }

        public async Task<Result> CreateCheckoutAsync(int planId, string userId, string siteUrl)
        {
            var secretKey = _configuration["Stripe:SecretKey"];
            if (string.IsNullOrWhiteSpace(secretKey))
                return Result.Fail("Ödəniş hələ aktiv deyil: Stripe açarı əlavə olunmayıb");

            var plan = await _context.MembershipPlans.FirstOrDefaultAsync(x => x.Id == planId && !x.IsDeleted);
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);

            if (plan == null || user == null)
                return Result.Fail("Plan tapılmadı");

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                CustomerEmail = user.Email,
                ClientReferenceId = user.Id,
                SuccessUrl = siteUrl + "/Membership/Success?sessionId={CHECKOUT_SESSION_ID}",
                CancelUrl = siteUrl + "/Membership/Cancel",
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = _configuration["Stripe:Currency"] ?? "usd",
                            UnitAmount = (long)(plan.Price * 100),
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "AnimeStream Premium - " + plan.Name,
                                Description = plan.Description
                            }
                        }
                    }
                }
            };

            try
            {
                var session = await new SessionService(new StripeClient(secretKey)).CreateAsync(options);

                await _context.Payments.AddAsync(new Payment
                {
                    AppUserId = user.Id,
                    MembershipPlanId = plan.Id,
                    Amount = plan.Price,
                    StripeSessionId = session.Id
                });
                await _context.SaveChangesAsync();

                return Result.Ok(session.Url);
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe checkout yaradilmadi");
                return Result.Fail("Ödəniş səhifəsi açılmadı, bir az sonra yenidən yoxla");
            }
        }

        public async Task<Result> ConfirmAsync(string? sessionId, string userId)
        {
            var payment = await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.StripeSessionId == sessionId && x.AppUserId == userId);

            if (payment == null)
                return Result.Fail("Ödəniş tapılmadı");

            if (payment.Status == PaymentStatus.Paid)
                return Result.Ok();

            try
            {
                var client = new StripeClient(_configuration["Stripe:SecretKey"]);
                var session = await new SessionService(client).GetAsync(payment.StripeSessionId);

                if (session.PaymentStatus != "paid")
                    return Result.Fail("Ödəniş hələ təsdiqlənməyib");

                await ActivateAsync(payment.StripeSessionId);
                return Result.Ok();
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe odenisi yoxlanmadi");
                return Result.Fail("Ödəniş yoxlanıla bilmədi, səhifəni yenilə");
            }
        }

        public async Task<bool> HandleWebhookAsync(string json, string? signature)
        {
            var webhookSecret = _configuration["Stripe:WebhookSecret"];
            if (string.IsNullOrWhiteSpace(webhookSecret) || string.IsNullOrWhiteSpace(signature))
                return false;

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json, signature, webhookSecret, throwOnApiVersionMismatch: false);

                if (stripeEvent.Data.Object is Session session)
                {
                    if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted && session.PaymentStatus == "paid")
                        await ActivateAsync(session.Id);

                    if (stripeEvent.Type == EventTypes.CheckoutSessionExpired)
                        await CancelAsync(session.Id);
                }

                return true;
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Stripe webhook qebul olunmadi");
                return false;
            }
        }

        private async Task ActivateAsync(string sessionId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var updated = await _context.Payments
                .Where(x => x.StripeSessionId == sessionId && x.Status != PaymentStatus.Paid)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(p => p.Status, PaymentStatus.Paid)
                    .SetProperty(p => p.PaidAt, DateTime.UtcNow));

            if (updated == 0)
                return;

            var payment = await _context.Payments
                .AsNoTracking()
                .Include(x => x.MembershipPlan)
                .FirstAsync(x => x.StripeSessionId == sessionId);

            var user = await _context.Users.FirstAsync(x => x.Id == payment.AppUserId);
            var startDate = user.PremiumUntil > DateTime.UtcNow ? user.PremiumUntil.Value : DateTime.UtcNow;
            user.PremiumUntil = startDate.AddDays(payment.MembershipPlan.DurationDays);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        private async Task CancelAsync(string sessionId)
        {
            await _context.Payments
                .Where(x => x.StripeSessionId == sessionId && x.Status == PaymentStatus.Pending)
                .ExecuteUpdateAsync(x => x.SetProperty(p => p.Status, PaymentStatus.Canceled));
        }
    }
}
