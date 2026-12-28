using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.SeasonDtos;
using AnimeStream.Core.Entities;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class AnimeProfile : Profile
    {
        public AnimeProfile()
        {
            CreateMap<Anime, AnimeCardDto>()
                .ForMember(x => x.EpisodeCount, opt => opt.MapFrom(x => x.Seasons.SelectMany(s => s.Episodes).Count()))
                .ForMember(x => x.FirstEpisodeId, opt => opt.MapFrom(x => x.Seasons
                    .SelectMany(s => s.Episodes)
                    .OrderBy(e => e.Season.SeasonNumber)
                    .ThenBy(e => e.EpisodeNumber)
                    .Select(e => (int?)e.Id)
                    .FirstOrDefault()))
                .ForMember(x => x.Genres, opt => opt.MapFrom(x => x.AnimeGenres.Select(g => g.Genre.Name)));

            CreateMap<Anime, AnimeListDto>()
                .ForMember(x => x.StudioName, opt => opt.MapFrom(x => x.Studio.Name))
                .ForMember(x => x.EpisodeCount, opt => opt.MapFrom(x => x.Seasons.SelectMany(s => s.Episodes).Count()));

            CreateMap<Anime, AnimeSearchDto>();

            CreateMap<Anime, AnimeSeasonsDto>()
                .ForMember(x => x.AnimeId, opt => opt.MapFrom(x => x.Id))
                .ForMember(x => x.AnimeTitle, opt => opt.MapFrom(x => x.Title))
                .ForMember(x => x.Seasons, opt => opt.Ignore());

            CreateMap<Anime, AnimeFormDto>()
                .ForMember(x => x.GenreIds, opt => opt.MapFrom(x => x.AnimeGenres.Select(g => g.GenreId)))
                .ForMember(x => x.Poster, opt => opt.Ignore())
                .ForMember(x => x.Banner, opt => opt.Ignore());

            CreateMap<AnimeFormDto, Anime>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.PosterUrl, opt => opt.Ignore())
                .ForMember(x => x.BannerUrl, opt => opt.Ignore())
                .ForMember(x => x.Title, opt => opt.MapFrom(x => x.Title.Trim()))
                .ForMember(x => x.Description, opt => opt.MapFrom(x => x.Description.Trim()))
                .ForMember(x => x.Rating, opt => opt.MapFrom(x => Math.Round(x.Rating, 1)));
        }
    }
}
