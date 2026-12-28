using AnimeStream.Buisnes.DTOs.UserDtos;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterDto, AppUser>()
                .ForMember(x => x.FullName, opt => opt.MapFrom(x => x.FullName.Trim()));

            CreateMap<AppUser, UserListDto>();

            CreateMap<AppUser, ProfileDto>()
                .ForMember(x => x.CommentCount, opt => opt.MapFrom(x => x.Comments.Count))
                .ForMember(x => x.LikeCount, opt => opt.MapFrom(x => x.EpisodeLikes.Count))
                .ForMember(x => x.WatchedCount, opt => opt.MapFrom(x => x.WatchHistories.Count(h => h.IsFinished)))
                .ForMember(x => x.Payments, opt => opt.MapFrom(x => x.Payments
                    .Where(p => p.Status == PaymentStatus.Paid)
                    .OrderByDescending(p => p.CreatedAt)));
        }
    }
}
