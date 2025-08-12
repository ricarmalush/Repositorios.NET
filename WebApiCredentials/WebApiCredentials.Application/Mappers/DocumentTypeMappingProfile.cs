using AutoMapper;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.DocumentType.Request;
using WebApiCredentials.Application.Dtos.DocumentType.Response;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Mappers
{
    public class DocumentTypeMappingProfile : Profile
    {
        public DocumentTypeMappingProfile()
        {
            CreateMap<DocumentType, DocumentTypeResponseDto>()
                .ForMember(x => x.DocumentTypeId, x => x.MapFrom(y => y.Id))
                .ForMember(x => x.StateDocumentType, x => x.MapFrom(y => y.State.Equals((int)StateTypes.Active) ? "Activo" : "Inactivo"))
                .ReverseMap();

            CreateMap<DocumentTypeRequestDto, DocumentType>();

            CreateMap<DocumentType, SelectResponse>()
                .ForMember(x => x.Description, x => x.MapFrom(y => y.Name))
                .ReverseMap();
        }
    }
}