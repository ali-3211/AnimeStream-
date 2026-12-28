using AnimeStream.Buisnes.DTOs.CommentDtos;
using AnimeStream.Core.Entities;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class CommentProfile : Profile
    {
        public CommentProfile()
        {
            CreateMap<Comment, CommentDto>()
                .ForMember(x => x.UserId, opt => opt.MapFrom(x => x.AppUserId))
                .ForMember(x => x.UserName, opt => opt.MapFrom(x => x.AppUser.UserName))
                .ForMember(x => x.AvatarUrl, opt => opt.MapFrom(x => x.AppUser.AvatarUrl))
                .ForMember(x => x.Replies, opt => opt.Ignore());

            CreateMap<CommentCreateDto, Comment>()
                .ForMember(x => x.ParentCommentId, opt => opt.Ignore())
                .ForMember(x => x.Content, opt => opt.MapFrom(x => x.Content.Trim()));
        }
    }
}
