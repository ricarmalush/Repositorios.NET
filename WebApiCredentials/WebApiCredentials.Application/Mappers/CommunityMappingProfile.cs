using AutoMapper;
using WebApiCredentials.Application.Dtos.Community.Request;
using WebApiCredentials.Application.Dtos.Community.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class CommunityMappingProfile : Profile
    {
        public CommunityMappingProfile()
        {
            CreateMap<Community, CommunityResponseDto>()
           .ForMember(x => x.CommunityId, x => x.MapFrom(y => y.Id))
           .ForMember(x => x.CommunityName, x => x.MapFrom(y => y.Name))
           .ForMember(x => x.CountryId, x => x.MapFrom(y => y.Province.CountryId))
           .ForMember(x => x.CountryName, x => x.MapFrom(y => y.Province.Country.Name))
           .ForMember(x => x.StateCommunity, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
           .ReverseMap();

            CreateMap<CommunityRequestDto, Community>();

            CreateMap<Community, CommunityByProvinceResponse>()
           .ForMember(x => x.comunityId, opt => opt.MapFrom(y => y.Id))
           .ForMember(x => x.communityName, opt => opt.MapFrom(y => y.Name))
           .ReverseMap();
        }
    }
}
