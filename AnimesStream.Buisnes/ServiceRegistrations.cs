using AnimeStream.Buisnes.Services.Implements;
using AnimeStream.Buisnes.Services.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnimeStream.Buisnes
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IHomeService, HomeService>();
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

            services.AddAutoMapper(options => { }, typeof(ServiceRegistrations).Assembly);
            services.AddFluentValidationAutoValidation(options => options.DisableDataAnnotationsValidation = true);
            services.AddValidatorsFromAssembly(typeof(ServiceRegistrations).Assembly);

            return services;
        }
    }
}
