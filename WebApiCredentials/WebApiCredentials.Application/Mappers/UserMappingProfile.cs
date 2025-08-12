using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.User.Request;
using WebApiCredentials.Application.Dtos.User.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserResponseDto>()
               .ForMember(x => x.UserID, x => x.MapFrom(y => y.Id))
               .ForMember(x => x.NumDocument, x => x.MapFrom(y => y.NumDocument))
               .ForMember(x => x.Name, x => x.MapFrom(y => y.Name))
               .ForMember(x => x.LastName1, x => x.MapFrom(y => y.LastName1))
               .ForMember(x => x.LastName2, x => x.MapFrom(y => y.LastName2))
               .ForMember(x => x.Address, x => x.MapFrom(y => y.Address))
               .ForMember(x => x.Email, x => x.MapFrom(y => y.Email))
               .ForMember(x => x.AuditCreateDate, x => x.MapFrom(y => y.AuditCreateDate))
               .ForMember(x => x.State, x => x.MapFrom(y => y.State))
                .ForMember(x => x.StateUser, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"));

            CreateMap<UserRequestDto, User>();

            CreateMap<User, SelectResponse>()
                .ForMember(x => x.Description, x => x.MapFrom(y => y.Name + " " + y.LastName1 + " " + y.LastName2))
                .ReverseMap();
        }
    }
}
