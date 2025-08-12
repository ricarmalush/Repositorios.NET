using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Menu.Response;
using WebApiCredentials.Application.Dtos.MenuRole.Request;
using WebApiCredentials.Application.Dtos.MenuRole.Response;
using WebApiCredentials.Application.Dtos.Roles.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class MenuRolesMappingProfile : Profile
    {
        public MenuRolesMappingProfile()
        {
            CreateMap<MenuRole, MenuRoleResponseDto>()
                .ForMember(x => x.MenuRoleId, x => x.MapFrom(y => y.Id))
                .ForMember(x => x.RoleId, x => x.MapFrom(y => y.Role != null ? y.Role.Id : null))
                .ForMember(x => x.RoleName, x => x.MapFrom(y => y.Role != null ? y.Role.Name : string.Empty))
                .ForMember(x => x.MenuId, x => x.MapFrom(y => y.Menu != null ? y.Menu.Id : null))
                .ForMember(x => x.MenuName, x => x.MapFrom(y => y.Menu != null ? y.Menu.Name : string.Empty))
                .ForMember(x => x.StateMenuRole, x => x.MapFrom(y => y.State == (int)StateTypes.Active ? "Activo" : "Inactivo"))
                .ForMember(x => x.auditCreateDate, x => x.MapFrom(y => y.AuditCreateDate)) 
                .ReverseMap();

            CreateMap<MenuRoleRequestDto, MenuRole>();

            CreateMap<MenuRole, SelectResponse>()
                .ForMember(x => x.Description, x => x.MapFrom(y =>
                    $"{(y.Role != null ? y.Role.Name : string.Empty)} -- {(y.Menu != null ? y.Menu.Name : string.Empty)}"))
                .ReverseMap();

            CreateMap<Menu, MenuResponseDto>().ReverseMap(); 
            CreateMap<Role, RoleResponseDto>().ReverseMap(); 
        }
    }
}