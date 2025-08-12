using AutoMapper;
using WebApiScheduleControl.Application.Commons.Select.Response;
using WebApiScheduleControl.Application.Dtos.Holiday.Request;
using WebApiScheduleControl.Application.Dtos.Holiday.Response;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Mappers
{
    public class HolidayMappingProfile : Profile
    {
        public HolidayMappingProfile()
        {
            CreateMap<Holiday, HolidayResponseDto>()
              .ForMember(x => x.HolidayId, x => x.MapFrom(y => y.Id))
              .ForMember(x => x.HolidayDate, x => x.MapFrom(y => y.HolidayDate.ToString("yyyy/MM/dd"))) // Formato solo de fecha
              .ForMember(x => x.StateHoliday, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
              .ReverseMap();

            CreateMap<HolidayRequestDto, Holiday>().ReverseMap();

            CreateMap<SelectResponseHolidays, Holiday>().ReverseMap();
        }
    }
}
