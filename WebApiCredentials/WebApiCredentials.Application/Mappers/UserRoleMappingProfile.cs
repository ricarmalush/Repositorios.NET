using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Roles.Request;
using WebApiCredentials.Application.Dtos.UserRole.Request;
using WebApiCredentials.Application.Dtos.UserRole.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class UserRoleMappingProfile : Profile
    {
        public UserRoleMappingProfile()
        {
            CreateMap<UserRole, UserRoleResponseDto>()
                .ForMember(x => x.UserRoleId, x => x.MapFrom(y => y.Id))
                .ForMember(x => x.RoleId, x => x.MapFrom(y => y.Role != null ? y.Role.Id : null))
                .ForMember(x => x.RoleName, x => x.MapFrom(y => y.Role != null ? y.Role.Name  : null))
                .ForMember(x => x.UserId, x => x.MapFrom(y => y.User != null ? y.User.Id : null))
                .ForMember(x => x.User, x => x.MapFrom(y => y.User != null ? $"{y.User.Name} {y.User.LastName1} {y.User.LastName2}" : null))
                .ForMember(x => x.StateUserRole, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
                .ReverseMap();

            CreateMap<UserRoleRequestDto, UserRole>();

            CreateMap<UserRole, SelectResponse>()
                .ForMember(x => x.Description, x => x.MapFrom(y =>
                    $"{(y.User != null ? y.User.Name : "")} {(y.User != null ? y.User.LastName1 : "")} {(y.User != null ? y.User.LastName2 : "")} -- {(y.Role != null ? y.Role.Name : "")}"))              
                .ReverseMap();
        }
    }
}