using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.DTOs.MembershipDtos;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using Stripe.Checkout;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipPlanRepositories _planRepository;
        private readonly IPaymentRepositories _paymentRepository;
        private readonly IUserRepositories _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ILogger<MembershipService> _logger;

        public MembershipService(
            IMembershipPlanRepositories planRepository,
            IPaymentRepositories paymentRepository,
            IUserRepositories userRepository,
            IMapper mapper,
            IConfiguration configuration,
            ILogger<MembershipService> logger)
        {
            _planRepository = planRepository;
            _paymentRepository = paymentRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<MembershipDto> GetAsync(string? userId)
        {
            var dto = new MembershipDto();

            var plans = await _planRepository.GetAll(x => !x.IsDeleted).OrderBy(x => x.DurationDays).ToListAsync();
            dto.Plans = _mapper.Map<List<PlanDto>>(plans);

            if (userId != null)
            {
                var user = await _userRepository.GetByIdAsync(userId);
                dto.PremiumUntil = user?.PremiumUntil;
            }

            return dto;
        }

        public async Task<Result> CreateCheckoutAsync(int planId, string userId, string siteUrl)
        {
            var secretKey = _configuration["Stripe:SecretKey"];
            if (string.IsNullOrWhiteSpace(secretKey))
                return Result.Fail("Ödəniş hələ aktiv deyil: Stripe açarı əlavə olunmayıb");

            var plan = await _planRepository.GetAsync(x => x.Id == planId && !x.IsDeleted);
            var user = await _userRepository.GetByIdAsync(userId);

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

                await _paymentRepository.AddAsync(new Payment
                {
                    AppUserId = user.Id,
                    MembershipPlanId = plan.Id,
                    Amount = plan.Price,
                    StripeSessionId = session.Id
                });
                await _paymentRepository.SaveAsync();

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
            var payment = await _paymentRepository.GetAsync(x => x.StripeSessionId == sessionId && x.AppUserId == userId, "AppUser", "MembershipPlan");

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

                await ActivateAsync(payment);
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

                var session = stripeEvent.Data.Object as Session;

                if (session == null)
                    return true;

                var payment = await _paymentRepository.GetAsync(x => x.StripeSessionId == session.Id, "AppUser", "MembershipPlan");

                if (payment == null || payment.Status == PaymentStatus.Paid)
                    return true;

                if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted && session.PaymentStatus == "paid")
                    await ActivateAsync(payment);

                if (stripeEvent.Type == EventTypes.CheckoutSessionExpired)
                {
                    payment.Status = PaymentStatus.Canceled;
                    await _paymentRepository.SaveAsync();
                }

                return true;
            }
            catch (StripeException ex)
            {
                _logger.LogWarning(ex, "Stripe webhook qebul olunmadi");
                return false;
            }
        }

        private async Task ActivateAsync(Payment payment)
        {
            var startDate = DateTime.UtcNow;

            if (payment.AppUser.PremiumUntil > startDate)
                startDate = payment.AppUser.PremiumUntil.Value;

            payment.Status = PaymentStatus.Paid;
            payment.PaidAt = DateTime.UtcNow;
            payment.AppUser.PremiumUntil = startDate.AddDays(payment.MembershipPlan.DurationDays);

            await _paymentRepository.SaveAsync();
        }
    }
}
