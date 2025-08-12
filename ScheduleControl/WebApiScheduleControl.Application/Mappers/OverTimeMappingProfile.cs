using AutoMapper;
using WebApiScheduleControl.Application.Dtos.OverTime.Response;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Mappers
{
    public class OverTimeMappingProfile : Profile
    {
        public OverTimeMappingProfile()
        {
            CreateMap<OverTime, OverTimeResponseDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.AuditCreateDate, opt => opt.MapFrom(src => src.AuditCreateDate))
                .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.Hours))
                .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Reason))
                .ForMember(dest => dest.Users, opt => opt.MapFrom(src => src.Users))
                .ForMember(x => x.FullName, x => x.MapFrom(src => $"{src.Users.First().Name} {src.Users.First().LastName1} {src.Users.First().LastName2}"))
                .ReverseMap();
        }
    }
}
