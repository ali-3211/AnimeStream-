using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Core.Entities;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class GenreProfile : Profile
    {
        public GenreProfile()
        {
            CreateMap<Genre, GenreRowDto>();

            CreateMap<Genre, NameListDto>()
                .ForMember(x => x.AnimeCount, opt => opt.MapFrom(x => x.AnimeGenres.Count));

            CreateMap<NameFormDto, Genre>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Name, opt => opt.MapFrom(x => x.Name.Trim()));
        }
    }
}
