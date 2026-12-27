using AnimeStream.Buisnes.Services.Implements;
using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AnimeStream.Buisnes
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAnimeService, AnimeService>();
            services.AddScoped<IEpisodeService, EpisodeService>();
            services.AddScoped<IGenreService, GenreService>();
            services.AddScoped<IStudioService, StudioService>();
            services.AddScoped<IWatchService, WatchService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IFavoriteService, FavoriteService>();
            services.AddScoped<IMembershipService, MembershipService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddHttpClient<IAniListService, AniListService>(client => client.Timeout = TimeSpan.FromSeconds(10));

            return services;
        }
    }
}
