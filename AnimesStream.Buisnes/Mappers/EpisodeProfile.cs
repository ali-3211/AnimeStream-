using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using AnimeStream.Buisnes.DTOs.SeasonDtos;
using AnimeStream.Core.Entities;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class EpisodeProfile : Profile
    {
        public EpisodeProfile()
        {
            CreateMap<Episode, EpisodeDto>()
                .ForMember(x => x.SeasonNumber, opt => opt.MapFrom(x => x.Season.SeasonNumber))
                .ForMember(x => x.AnimeId, opt => opt.MapFrom(x => x.Season.AnimeId))
                .ForMember(x => x.AnimeTitle, opt => opt.MapFrom(x => x.Season.Anime.Title))
                .ForMember(x => x.Color, opt => opt.MapFrom(x => x.Season.Anime.Color))
                .ForMember(x => x.ThumbnailUrl, opt => opt.MapFrom(x => x.ThumbnailUrl ?? x.Season.Anime.BannerUrl ?? x.Season.Anime.PosterUrl))
                .ForMember(x => x.CanPreview, opt => opt.MapFrom(x => !x.IsPremium && !x.VideoUrl.StartsWith("demo-")));

            CreateMap<Episode, EpisodeFormDto>()
                .ForMember(x => x.SeasonNumber, opt => opt.MapFrom(x => x.Season.SeasonNumber))
                .ForMember(x => x.AnimeId, opt => opt.MapFrom(x => x.Season.AnimeId))
                .ForMember(x => x.AnimeTitle, opt => opt.MapFrom(x => x.Season.Anime.Title));

            CreateMap<EpisodeFormDto, Episode>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.ThumbnailUrl, opt => opt.Ignore())
                .ForMember(x => x.Title, opt => opt.MapFrom(x => x.Title.Trim()));

            CreateMap<Season, SeasonDto>()
                .ForMember(x => x.Episodes, opt => opt.MapFrom(x => x.Episodes.OrderBy(e => e.EpisodeNumber)));

            CreateMap<SeasonFormDto, Season>()
                .ForMember(x => x.Title, opt => opt.MapFrom(x => string.IsNullOrWhiteSpace(x.Title) ? null : x.Title.Trim()));
        }
    }
}
