
using AutoMapper;
using WebApiScheduleControl.Application.Dtos.SigningUp.Request;
using WebApiScheduleControl.Application.Dtos.SigningUp.Response;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Mappers
{
    public class SigningMappingProfile : Profile
    {
        public SigningMappingProfile()
        {
            // Mapeo de SigningUp a SigningUpResponseDto
            CreateMap<SigningUp, SigningUpResponseDto>()
                .ForMember(dest => dest.SigningUpId, opt => opt.MapFrom(src => src.Id)) 
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.SigningDateTime, opt => opt.MapFrom(src => src.SigningDateTime))
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Latitude))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Longitude))
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.ProvinceId))
                .ForMember(dest => dest.CommunityId, opt => opt.MapFrom(src => src.CommunityId))
                .ForMember(dest => dest.ClockCreateBy, opt => opt.MapFrom(src => src.ClockCreateBy))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => MapType(src.Type))) 
                .ForMember(dest => dest.Cause, opt => opt.MapFrom(src => src.Cause))
                .ForMember(dest => dest.StateClock, opt => opt.MapFrom(src => src.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
                .ForMember(dest => dest.AuditCreateDate, opt => opt.MapFrom(src => src.AuditCreateDate)) 
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Users.Count > 0 ?
                    $"{src.Users.First().Name} {src.Users.First().LastName1} {src.Users.First().LastName2}".Trim() :
                    "Nombre desconocido")) // Directamente en el mapeo
                .ReverseMap();

            // Mapeo de SigningUpRequestDto a SigningUp
            CreateMap<SigningUpRequestDto, SigningUp>()
                .ForMember(dest => dest.SigningDateTime, opt => opt.MapFrom(src => src.SigningDateTime))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.ProvinceId))
                .ForMember(dest => dest.CommunityId, opt => opt.MapFrom(src => src.CommunityId))
                .ForMember(dest => dest.Cause, opt => opt.MapFrom(src => src.Cause))
                .ReverseMap();

            CreateMap<SigningUp, AccessPointResponseDto>()
                .ForMember(dest => dest.SigningUpId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.SigningDateTime, opt => opt.MapFrom(src => src.SigningDateTime.ToString("hh:mm tt")))
                .ForMember(dest => dest.Place, opt => opt.MapFrom(src => src.Street))
                .ForMember(dest => dest.Hour, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.StreetAccessPoint, opt => opt.MapFrom(src => src.Type + "-" + src.SigningDateTime.ToString("yyyy-MM-dd")));

            CreateMap<SigningUp, AccessPointResponseDto>()
                .ForMember(dest => dest.SigningUpId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.SigningDateTime, opt => opt.MapFrom(src => src.SigningDateTime.ToString("hh:mm tt")))
                .ForMember(dest => dest.Place, opt => opt.MapFrom(src => src.Street))
                .ForMember(dest => dest.Hour, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => MapType(src.Type)))
                .ForMember(dest => dest.StreetAccessPoint, opt => opt.MapFrom(src => src.Type + "-" + src.SigningDateTime.ToString("dd-MM-yyyy")));

            CreateMap<SigningUp, SelectAccessPointResponseDto>()
                .ForMember(dest => dest.SigningUpId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.StreetAccessPoint, opt => opt.MapFrom(src => $"{MapType(src.Type)} - {src.SigningDateTime.ToString("dd-MM-yyyy")}"));
        }

        private string MapType(string type)
        {
            return type switch
            {
                "Entrance" => "Inicio de Jornada",
                "LunchBreak" => "Salida para Almorzar",
                "ReturnLunch" => "Regreso de Almorzar",
                "FoodBreak" => "Salida para Comida",
                "ReturnFood" => "Regreso de Comida",
                "EndDay" => "Final de Jornada",
                _ => "Desconocido" // Valor predeterminado en caso de que no coincida con ningún tipo conocido
            };
        }
    }

}
