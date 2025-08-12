
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Dtos.Province.Request;
using WebApiCredentials.Application.Dtos.Province.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class ProvinceApplication : IProvinceApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApiCredentialsContext _context;
        private readonly IMapper _mapper;
        private readonly ProvinceValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;

        public ProvinceApplication(IUnitOfWork unitOfWork, ApiCredentialsContext context, IMapper mapper, ProvinceValidator validationRules, IOrderingQuery orderingQuery)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
        }

        public async Task<BaseResponse<IEnumerable<ProvinceResponseDto>>> ListProvinces(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<ProvinceResponseDto>>();

            try
            {
                //Eager Loading con Include para incluir la entidad Country al cargar Province. Una mejor Performance realiza un único join en la consulta SQL
                var query = _unitOfWork.Province.GetAllQueryable()
                    .AsNoTracking()
                    .Include(province => province.Country)
                    .Select(province => new
                    {
                        Province = province,
                        Country = province.Country
                    });


                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    query = filters.NumFilter switch
                    {
                        1 => query.Where(c => c.Country != null && c.Country.Name.Contains(filters.TextFilter)),
                        2 => query.Where(c => c.Province != null && c.Province.Name.Contains(filters.TextFilter)),
                        _ => query
                    };
                }

                if (filters.StateFilter is not null)
                    query = query.Where(x => x.Province.State.Equals(filters.StateFilter));

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    query = query.Where(x => x.Province.AuditCreateDate >= startDate && x.Province.AuditCreateDate < endDate);
                }

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, query.Select(x => x.Province).Include(x => x.Country), !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await query.CountAsync();
                response.Data = _mapper.Map<IEnumerable<ProvinceResponseDto>>(items);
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

        public async Task<BaseResponse<ProvinceResponseDto>> ProvinceById(int provinceId)
        {
            var response = new BaseResponse<ProvinceResponseDto>();

            try
            {
                var province = await _context.Provinces
                    .AsNoTracking()
                    .Include(p => p.Country)
                    .Include(p => p.Communities)
                    .FirstOrDefaultAsync(p => p.Id == provinceId);

                response.IsSuccess = province != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = response.IsSuccess ? _mapper.Map<ProvinceResponseDto>(province) : null;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<IEnumerable<ProvinceByCountryResponse>>> ProvinceByCountry(int countryId)
        {
            var response = new BaseResponse<IEnumerable<ProvinceByCountryResponse>>();

            try
            {
                var provinces = await _context.Provinces.Where(x => x.State == 1 && x.CountryId == countryId)
                    .AsNoTracking()
                    .Include(p => p.Country)
                    .ToListAsync();

                response.IsSuccess = provinces.Count > 0;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = response.IsSuccess ? _mapper.Map<IEnumerable<ProvinceByCountryResponse>>(provinces) : null;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterProvince(ProvinceRequestDto requestDto)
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

                // Verificar si ya existe una provincia con el mismo nombre en la base de datos
                var existingProvince = await _unitOfWork.Province.GetByNameAsync(requestDto.Name);
                if (existingProvince.Any())
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_EXISTS;
                    return response;
                }

                var province = _mapper.Map<Province>(requestDto);
                response.Data = await _unitOfWork.Province.RegisterAsync(province);

                response.IsSuccess = response.Data;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_SAVE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> EditProvince(int provinceId, ProvinceRequestDto requestDto)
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

                var proEdit = await ProvinceById(provinceId);

                if (proEdit.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (proEdit.Data.Communities.Count != 0 && requestDto.State == 0)
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_INACTIVE;
                    return response;
                }

                if (proEdit.Data.ProvinceName != requestDto.Name)
                {
                    bool exists = await _context.Provinces.AnyAsync(e => e.Name == requestDto.Name && e.State == 1);
                    if (exists)
                    {
                        response.IsSuccess = false;
                        response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                        return response;
                    }
                }

                var province = _mapper.Map<Province>(requestDto);
                province.Id = provinceId;
                response.Data = await _unitOfWork.Province.EditAsync(province);

                response.IsSuccess = response.Data;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_UPDATE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RemoveProvince(int provinceId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (provinceId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var province = await ProvinceById(provinceId);
                if (province.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedCommunities = await _unitOfWork.Community.GetAllQueryable()
                    .AnyAsync(c => c.ProvinceId == provinceId);

                if (relatedCommunities)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.Province.RemoveAsync(provinceId);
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
        public async Task<BaseResponse<ProvinceResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<ProvinceResponseDto>();

            try
            {
                var province = await _unitOfWork.Province.GetByNameAsync(name);

                response.IsSuccess = province.Any();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_EXISTS : ApplicationMessage.MESSAGE_QUERY_EMPTY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RecoverDeletedProvince(int provinceId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var province = await ProvinceById(provinceId);

                if (province.Data == null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.Province.RecoverDeleteAsync(provinceId);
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
