using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Company.Request;
using WebApiCredentials.Application.Dtos.Company.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class CompanyMappingProfile : Profile
    {
        public CompanyMappingProfile()
        {
            CreateMap<Company, CompanyResponseDto>()
               .ForMember(x => x.CountryId, x => x.MapFrom(y => y.Community!.Province!.Country.Id))
               .ForMember(x => x.ProvinceId, x => x.MapFrom(y => y.Community!.Province!.Id))
               .ForMember(x => x.CompanyId, x => x.MapFrom(y => y.Id))
               .ForMember(x => x.DocumentTypeId, x => x.MapFrom(y => y.DocumentTypeId))
               .ForMember(x => x.CompanyName, x => x.MapFrom(y => y.Name))
               .ForMember(x => x.CommunityId, y => y.MapFrom(z => z.Community != null ? z.Community.Id : (int?)null))
               .ForMember(x => x.StateCompany, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
               .ForMember(dest => dest.DocumentName, opt => opt.MapFrom(src => src.DocumentType != null ? src.DocumentType.Name : null))
               .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src =>
                         src.Community != null && src.Community.Province != null && src.Community.Province.Country != null ? src.Community.Province.Country.Name : null))
               .ForMember(dest => dest.ProvinceName, opt => opt.MapFrom(src =>
                         src.Community != null && src.Community.Province != null ? src.Community.Province.Name : null));


            CreateMap<CompanyRequestDto, Company>();

            CreateMap<Company, SelectResponse>()
                .ForMember(x => x.Description, x => x.MapFrom(y => y.Name))
                .ReverseMap();
        }
    }
}

