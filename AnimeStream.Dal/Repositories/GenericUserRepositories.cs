using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using Microsoft.AspNetCore.Identity;

namespace AnimeStream.Dal.Repositories
{
    public class GenericUserRepositories<TIdentity> : IGenericUserRepositories<TIdentity> where TIdentity : AppUser, new()
    {
        protected readonly UserManager<TIdentity> _userManager;
        protected readonly SignInManager<TIdentity> _signInManager;

        public GenericUserRepositories(UserManager<TIdentity> userManager, SignInManager<TIdentity> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IQueryable<TIdentity> GetAll()
        {
            return _userManager.Users;
        }

        public async Task<TIdentity?> GetByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<TIdentity?> GetByNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<TIdentity?> GetByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<IdentityResult> CreateAsync(TIdentity user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<IdentityResult> UpdateAsync(TIdentity user)
        {
            return await _userManager.UpdateAsync(user);
        }

        public async Task<IdentityResult> ChangePasswordAsync(TIdentity user, string currentPassword, string newPassword)
        {
            return await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        }

        public async Task<IdentityResult> UpdateSecurityStampAsync(TIdentity user)
        {
            return await _userManager.UpdateSecurityStampAsync(user);
        }

        public async Task<IdentityResult> AddToRoleAsync(TIdentity user, string role)
        {
            return await _userManager.AddToRoleAsync(user, role);
        }

        public async Task<IdentityResult> RemoveFromRolesAsync(TIdentity user, IEnumerable<string> roles)
        {
            return await _userManager.RemoveFromRolesAsync(user, roles);
        }

        public async Task<IList<string>> GetRolesAsync(TIdentity user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        public async Task<SignInResult> CheckPasswordSignInAsync(TIdentity user, string password)
        {
            return await _signInManager.CheckPasswordSignInAsync(user, password, true);
        }

        public async Task SignInAsync(TIdentity user, bool rememberMe)
        {
            await _signInManager.SignInAsync(user, rememberMe);
        }

        public async Task RefreshSignInAsync(TIdentity user)
        {
            await _signInManager.RefreshSignInAsync(user);
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
