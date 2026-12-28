using AnimeStream.Buisnes.DTOs.MembershipDtos;
using AnimeStream.Core.Entities;
using AutoMapper;

namespace AnimeStream.Buisnes.Mappers
{
    public class MembershipProfile : Profile
    {
        public MembershipProfile()
        {
            CreateMap<MembershipPlan, PlanDto>();

            CreateMap<Payment, PaymentDto>()
                .ForMember(x => x.UserName, opt => opt.MapFrom(x => x.AppUser.UserName))
                .ForMember(x => x.PlanName, opt => opt.MapFrom(x => x.MembershipPlan.Name));
        }
    }
}
