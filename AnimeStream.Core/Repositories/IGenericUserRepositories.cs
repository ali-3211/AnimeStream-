using AnimeStream.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace AnimeStream.Core.Repositories
{
    public interface IGenericUserRepositories<TIdentity> where TIdentity : AppUser, new()
    {
        IQueryable<TIdentity> GetAll();
        Task<TIdentity?> GetByIdAsync(string id);
        Task<TIdentity?> GetByNameAsync(string userName);
        Task<TIdentity?> GetByEmailAsync(string email);
        Task<IdentityResult> CreateAsync(TIdentity user, string password);
        Task<IdentityResult> UpdateAsync(TIdentity user);
        Task<IdentityResult> ChangePasswordAsync(TIdentity user, string currentPassword, string newPassword);
        Task<IdentityResult> UpdateSecurityStampAsync(TIdentity user);
        Task<IdentityResult> AddToRoleAsync(TIdentity user, string role);
        Task<IdentityResult> RemoveFromRolesAsync(TIdentity user, IEnumerable<string> roles);
        Task<IList<string>> GetRolesAsync(TIdentity user);
        Task<SignInResult> CheckPasswordSignInAsync(TIdentity user, string password);
        Task SignInAsync(TIdentity user, bool rememberMe);
        Task RefreshSignInAsync(TIdentity user);
        Task SignOutAsync();
    }
}
