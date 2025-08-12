using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Province.Request;
using WebApiCredentials.Application.Dtos.Province.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class ProvinceMappingProfile : Profile
    {
        public ProvinceMappingProfile()
        {
            CreateMap<Province, ProvinceResponseDto>()
            .ForMember(x => x.ProvinceId, x => x.MapFrom(y => y.Id))
            .ForMember(x => x.StateProvince, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
            .ForMember(x => x.ProvinceName, x => x.MapFrom(y => y.Name))
            .ForMember(x => x.CountryName, x => x.MapFrom(y => y.Country.Name))
            .ReverseMap();

            CreateMap<ProvinceRequestDto, Province>();

            CreateMap<Province, ProvinceByCountryResponse>()
                .ForMember(x => x.provinceId, x => x.MapFrom(y => y.Id))
                .ForMember(x => x.provinceName, x => x.MapFrom(y => y.Name))
                .ReverseMap();
        }
    }
}
