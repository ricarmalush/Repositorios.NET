using AutoMapper;
using WebApiScheduleControl.Application.Dtos.Vacation.Request;
using WebApiScheduleControl.Application.Dtos.Vacation.Response;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Mappers
{
    public class VacationMappingProfile : Profile
    {
        public VacationMappingProfile()
        {
            CreateMap<Vacation, VacationResponseDto>()
                 .ForMember(x => x.VacationId, x => x.MapFrom(y => y.Id))
                 .ForMember(x => x.UserId, x => x.MapFrom(y => y.UserId))
                 .ForMember(x => x.DaysEnjoned, x => x.MapFrom(y => y.DaysEnjoned))
                 .ForMember(x => x.PendingDays, x => x.MapFrom(y => y.PendingDays))
                 .ForMember(x => x.StartDate, x => x.MapFrom(y => y.StartDate.ToString("yyyy/MM/dd"))) // Formato solo de fecha
                 .ForMember(x => x.EndDate, x => x.MapFrom(y => y.EndDate.ToString("yyyy/MM/dd"))) // Formato solo de fecha
                 .ForMember(x => x.FullName, x => x.MapFrom(src => $"{src.Users.First().Name} {src.Users.First().LastName1} {src.Users.First().LastName2}"))
                 .ForMember(x => x.Status, x => x.MapFrom(y => y.Status))
                 .ForMember(x => x.StateVacation, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
                 .ReverseMap();

            CreateMap<VacationRequestDto, Vacation>().ReverseMap();

            CreateMap<VacationRequestDto, User>().ReverseMap();
        }
    }
}
