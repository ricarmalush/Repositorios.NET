using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.DocumentType.Request;
using WebApiCredentials.Application.Dtos.DocumentType.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class DocumentTypeApplication : IDocumentTypeApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly DocumentTypeValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiCredentialsContext _context;

        public DocumentTypeApplication(IUnitOfWork unitOfWork, IMapper mapper, DocumentTypeValidator validationRules, IOrderingQuery orderingQuery, ApiCredentialsContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<DocumentTypeResponseDto>>> ListDocumentTypes(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<DocumentTypeResponseDto>>();

            try
            {
                var documentType = _unitOfWork.DocumentType.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                    documentType = documentType.Where(x => x.Name.Contains(filters.TextFilter));

                if (filters.StateFilter is not null)
                    documentType = documentType.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    documentType = documentType.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                if (filters.Sort is null)
                    filters.Sort = "Id";

                var items = await _orderingQuery.Ordering(filters, documentType, !(bool)filters.Download!).ToListAsync();

                // Construir la respuesta
                response.IsSuccess = true;
                response.TotalRecords = await documentType.CountAsync();
                response.Data = _mapper.Map<IEnumerable<DocumentTypeResponseDto>>(items);
                response.Message = ApplicationMessage.MESSAGE_QUERY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectDocumentTypes()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var documentType = await _unitOfWork.DocumentType.GetAllAsync();

                response.IsSuccess = documentType != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<SelectResponse>>(documentType);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<DocumentTypeResponseDto>> DocumentTypeById(int documentTypeId)
        {
            var response = new BaseResponse<DocumentTypeResponseDto>();

            try
            {
                var documentType = await _unitOfWork.DocumentType.GetByIdAsync(documentTypeId);

                response.IsSuccess = documentType != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<DocumentTypeResponseDto>(documentType);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterDocumentType(DocumentTypeRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            var validationResult = await _validationRules.ValidateAsync(requestDto);

            try
            {
                if (!validationResult.IsValid)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                    response.Errors = validationResult.Errors;
                    return response;
                }

                var exist = await GetByNameAsync(requestDto.Name);
                if (exist.IsSuccess)
                {
                    response.IsSuccess = false;
                    response.Message = exist.Message;
                    return response;
                }

                var documentType = _mapper.Map<DocumentType>(requestDto);
                response.Data = await _unitOfWork.DocumentType.RegisterAsync(documentType);

                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_SAVE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse<bool>> EditDocumentType(int documentTypeId, DocumentTypeRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                // Validación de la solicitud
                var validationResult = await _validationRules.ValidateAsync(requestDto);
                if (!validationResult.IsValid)
                {
                    response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                    response.Errors = validationResult.Errors;
                    return response;
                }

                var doEdit = await DocumentTypeById(documentTypeId);
                if (doEdit.Data is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (doEdit.Data.Name != requestDto.Name && await _context.DocumentTypes.AnyAsync(e => e.Name == requestDto.Name && e.State == 1))
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                if (doEdit.Data.UserCompany.Count != 0 && requestDto.State == 0)
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_INACTIVE;
                    return response;
                }

                var documentType = _mapper.Map<DocumentType>(requestDto);
                documentType.Id = documentTypeId;
                var success = await _unitOfWork.DocumentType.EditAsync(documentType);

                response.Data = success;
                response.IsSuccess = success;
                response.Message = success ? ApplicationMessage.MESSAGE_UPDATE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
        public async Task<BaseResponse<bool>> RemoveDocumentType(int documentTypeId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (documentTypeId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var documentType = await DocumentTypeById(documentTypeId);
                if (documentType.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedDocumentypes = await _unitOfWork.DocumentType.GetAllQueryable()
                    .Include(x => x.Companies).ThenInclude(x => x.DocumentType).FirstOrDefaultAsync(x => x.Id == documentTypeId);

                if (relatedDocumentypes != null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.DocumentType.RemoveAsync(documentTypeId);
                    response.IsSuccess = response.Data;
                    response.Message = response.Data ? ApplicationMessage.MESSAGE_DELETE : ApplicationMessage.MESSAGE_FAILED;
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
        public async Task<BaseResponse<DocumentTypeResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<DocumentTypeResponseDto>();

            try
            {
                var documentypeExists = await _unitOfWork.DocumentType.GetByNameAsync(name);

                response.IsSuccess = documentypeExists.Any();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_EXISTS : string.Empty;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RecoverDeletedDocumentType(int documentTypeId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var documentType = await DocumentTypeById(documentTypeId);
                if (documentType.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.DocumentType.RecoverDeleteAsync(documentTypeId);
                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
    }
}
