using AutoMapper;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Request;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Response;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Mappers
{
    public class AnnualLeaveMappingProfile : Profile
    {
        public AnnualLeaveMappingProfile()
        {
            CreateMap<AnnualLeaveBalance, AnnualLeaveBalanceResponseDto>()
                .ForMember(x => x.AnnualLeaveId, x => x.MapFrom(y => y.Id))
                .ForMember(x => x.UserId, x => x.MapFrom(y => y.UserId))
                .ForMember(x => x.FullName, x => x.MapFrom(src => $"{src.Users.First().Name} {src.Users.First().LastName1} {src.Users.First().LastName2}"))
                .ForMember(x => x.Anyo, x => x.MapFrom(y => y.Anyo))
                .ForMember(x => x.StateAnnualLeaveBalance, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
                .ReverseMap();

            CreateMap<AnnualLeaveBalanceRequestDto, AnnualLeaveBalance>().ReverseMap();

            CreateMap<AnnualLeaveBalanceRequestDto, User>().ReverseMap();

        }
    }
}
