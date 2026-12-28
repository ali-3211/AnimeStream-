using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace AnimeStream.Dal
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepositories, UserRepository>();
            services.AddScoped<IAnimeRepositories, AnimeRepository>();
            services.AddScoped<IAnimeGenreRepositories, AnimeGenreRepository>();
            services.AddScoped<IGenreRepositories, GenreRepository>();
            services.AddScoped<IStudioRepositories, StudioRepository>();
            services.AddScoped<ISeasonRepositories, SeasonRepository>();
            services.AddScoped<IEpisodeRepositories, EpisodeRepository>();
            services.AddScoped<IEpisodeLikeRepositories, EpisodeLikeRepository>();
            services.AddScoped<ICommentRepositories, CommentRepository>();
            services.AddScoped<IFavoriteRepositories, FavoriteRepository>();
            services.AddScoped<IWatchHistoryRepositories, WatchHistoryRepository>();
            services.AddScoped<IMembershipPlanRepositories, MembershipPlanRepository>();
            services.AddScoped<IPaymentRepositories, PaymentRepository>();

            return services;
        }
    }
}
