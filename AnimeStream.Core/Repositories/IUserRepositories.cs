using AnimeStream.Core.Entities;

namespace AnimeStream.Core.Repositories
{
    public interface IUserRepositories : IGenericUserRepositories<AppUser>
    {
        Task<Dictionary<string, string>> GetRoleNamesAsync(List<string> userIds);
    }
}
