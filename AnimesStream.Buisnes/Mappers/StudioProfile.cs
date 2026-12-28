using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Core.Entities;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class StudioProfile : Profile
    {
        public StudioProfile()
        {
            CreateMap<Studio, NameListDto>()
                .ForMember(x => x.AnimeCount, opt => opt.MapFrom(x => x.Animes.Count));

            CreateMap<NameFormDto, Studio>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Name, opt => opt.MapFrom(x => x.Name.Trim()));
        }
    }
}
