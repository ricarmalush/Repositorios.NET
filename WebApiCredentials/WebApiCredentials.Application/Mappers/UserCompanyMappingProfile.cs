using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.UserCompany.Request;
using WebApiCredentials.Application.Dtos.UserCompany.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class UserCompanyMappingProfile : Profile
    {
        public UserCompanyMappingProfile()
        {
            CreateMap<UserCompany, UserCompanyResponseDto>()
                .ForMember(dest => dest.UserCompanyId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.User.Name} {src.User.LastName1} {src.User.LastName2}"))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Companies.Name))
                .ForMember(dest => dest.StateUserCompany, opt => opt.MapFrom(src => src.State == (int)StateTypes.Active ? "Activo" : "Inactivo"));

            CreateMap<UserCompanyRequestDto, UserCompany>();

            CreateMap<UserCompany, SelectResponse>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => $"{src.User.Name ?? string.Empty} {src.User.LastName1 ?? string.Empty} {src.User.LastName2 ?? string.Empty}".Trim()))
                .ReverseMap();
        }
    }
}
