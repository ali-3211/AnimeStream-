using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AccountVMs;
using AnimeStream.Buisnes.ViewModels.MembershipVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Dal.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;

        public AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, AppDbContext context, IFileService fileService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _fileService = fileService;
        }

        public async Task<List<string>> RegisterAsync(RegisterVM vm)
        {
            var user = new AppUser
            {
                FullName = vm.FullName.Trim(),
                UserName = vm.UserName,
                Email = vm.Email
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
                return result.Errors.Select(x => x.Description).ToList();

            await _userManager.AddToRoleAsync(user, nameof(UserRole.Member));
            await _signInManager.SignInAsync(user, false);

            return new List<string>();
        }

        public async Task<Result> LoginAsync(LoginVM vm)
        {
            var user = await _userManager.FindByNameAsync(vm.UserNameOrEmail)
                ?? await _userManager.FindByEmailAsync(vm.UserNameOrEmail);

            if (user == null)
                return Result.Fail("Email, istifadəçi adı və ya şifrə yanlışdır");

            var result = await _signInManager.CheckPasswordSignInAsync(user, vm.Password, true);

            if (result.IsLockedOut)
                return Result.Fail("Çox sayda səhv cəhd oldu, 5 dəqiqə sonra yenidən yoxla");

            if (!result.Succeeded)
                return Result.Fail("Email, istifadəçi adı və ya şifrə yanlışdır");

            if (user.IsBanned)
                return Result.Fail("Hesabın admin tərəfindən bağlanıb");

            await _signInManager.SignInAsync(user, vm.RememberMe);
            return Result.Ok();
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<ProfileVM?> GetProfileAsync(string userId)
        {
            var vm = await _context.Users
                .Where(x => x.Id == userId)
                .Select(x => new ProfileVM
                {
                    UserName = x.UserName!,
                    Email = x.Email!,
                    AvatarUrl = x.AvatarUrl,
                    CreatedAt = x.CreatedAt,
                    PremiumUntil = x.PremiumUntil,
                    CommentCount = x.Comments.Count,
                    LikeCount = x.EpisodeLikes.Count,
                    WatchedCount = x.WatchHistories.Count(h => h.IsFinished),
                    Update = new ProfileUpdateVM { FullName = x.FullName }
                })
                .FirstOrDefaultAsync();

            if (vm == null)
                return null;

            vm.Payments = await _context.Payments
                .Where(x => x.AppUserId == userId && x.Status == PaymentStatus.Paid)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new PaymentVM
                {
                    UserName = x.AppUser.UserName!,
                    PlanName = x.MembershipPlan.Name,
                    Amount = x.Amount,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            return vm;
        }

        public async Task<Result> UpdateProfileAsync(string userId, ProfileUpdateVM vm)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Fail("İstifadəçi tapılmadı");

            if (vm.Avatar != null)
            {
                var error = await _fileService.CheckImageAsync(vm.Avatar);
                if (error != null)
                    return Result.Fail(error);

                var oldAvatar = user.AvatarUrl;
                user.AvatarUrl = await _fileService.SaveImageAsync(vm.Avatar, "avatars");
                _fileService.DeleteImage(oldAvatar);
            }

            user.FullName = vm.FullName.Trim();
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return Result.Fail(result.Errors.First().Description);

            return Result.Ok("Profil yeniləndi");
        }

        public async Task<List<string>> ChangePasswordAsync(string userId, ChangePasswordVM vm)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new List<string> { "İstifadəçi tapılmadı" };

            var result = await _userManager.ChangePasswordAsync(user, vm.CurrentPassword, vm.NewPassword);
            if (!result.Succeeded)
                return result.Errors.Select(x => x.Description).ToList();

            await _signInManager.RefreshSignInAsync(user);
            return new List<string>();
        }
    }
}
