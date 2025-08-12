using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Country.Request;
using WebApiCredentials.Application.Dtos.Country.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class CountryMappingProfile : Profile
    {
        public CountryMappingProfile()
        {
            CreateMap<Country, CountryResponseDto>()
            .ForMember(x => x.CountryId, opt => opt.MapFrom(y => y.Id))
            .ForMember(x => x.StateCountry, opt => opt.MapFrom(y => StateHelper.GetState(y.State)))
            .ReverseMap();

            CreateMap<CountryRequestDto, Country>();

            CreateMap<Country, SelectResponse>()
                .ForMember(dto => dto.Description, opt => opt.MapFrom(entity => entity.Name))
                .ReverseMap();
        }


    }
}
