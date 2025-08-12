using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Company.Request;
using WebApiCredentials.Application.Dtos.Company.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class CompanyApplication : ICompanyApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApiCredentialsContext _context;
        private readonly IMapper _mapper;
        private readonly CompanyValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;

        public CompanyApplication(IUnitOfWork unitOfWork, ApiCredentialsContext context, IMapper mapper, CompanyValidator validationRules, IOrderingQuery orderingQuery)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
        }

        public async Task<BaseResponse<IEnumerable<CompanyResponseDto>>> ListCompanies(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<CompanyResponseDto>>();

            try
            {
                var query = from company in _unitOfWork.Company.GetAllQueryable()
                            select new { Company = company };


               if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            query = query.Where(x => x.Company.Name!.Contains(filters.TextFilter));
                            break;
                        case 2:
                            query = query.Where(x => x.Company.Email!.Contains(filters.TextFilter));
                            break;
                    }
                }

                if (filters.StateFilter is not null)
                {
                    query = query.Where(x => x.Company.State.Equals(filters.StateFilter));
                }

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    query = query.Where(x => x.Company.AuditCreateDate >= startDate && x.Company.AuditCreateDate < endDate);
                }

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, query.Select(x => x.Company).Include(x => x.Community).ThenInclude(x => x.Province).ThenInclude(x => x.Country).Include(x => x.DocumentType), !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await query.CountAsync();
                response.Data = _mapper.Map<IEnumerable<CompanyResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectCompanies()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var companies = await _unitOfWork.Company.GetAllAsync();

                if (companies is not null)
                {
                    response.IsSuccess = true;
                    response.Data = _mapper.Map<IEnumerable<SelectResponse>>(companies);
                    response.Message = ApplicationMessage.MESSAGE_QUERY;
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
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

        public async Task<BaseResponse<CompanyResponseDto>> CompanyById(int companyId)
        {
            var response = new BaseResponse<CompanyResponseDto>();

            try
            {
                var company = await _context.Companies
                     .Include(c => c.Community)
                         .ThenInclude(p => p.Province)
                             .ThenInclude(p => p.Country)
                     .FirstOrDefaultAsync(p => p.Id == companyId);

                response.IsSuccess = company != null;
                response.Data = company != null ? _mapper.Map<CompanyResponseDto>(company) : null;
                response.Message = company != null ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }


        public async Task<BaseResponse<bool>> RegisterCompany(CompanyRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();
            var validationResult = await _validationRules.ValidateAsync(requestDto);

            if (!validationResult.IsValid)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                response.Errors = validationResult.Errors;
                return response;
            }

            try
            {
                var exist = await GetByNameAsync(requestDto.Name);

                if (exist.IsSuccess)
                {
                    response.IsSuccess = false;
                    response.Message = exist.Message;
                }
                else
                {
                    var company = _mapper.Map<Company>(requestDto);
                    var registerResult = await _unitOfWork.Company.RegisterAsync(company);

                    response.IsSuccess = registerResult;
                    response.Data = registerResult;
                    response.Message = registerResult
                        ? ApplicationMessage.MESSAGE_SAVE
                        : ApplicationMessage.MESSAGE_FAILED;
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

        public async Task<BaseResponse<bool>> EditCompany(int companyId, CompanyRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();
            var validationResult = await _validationRules.ValidateAsync(requestDto);

            if (!validationResult.IsValid)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                response.Errors = validationResult.Errors;
                return response;
            }

            var comEdit = await CompanyById(companyId);
            if (comEdit.Data is null)
            {
                response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                return response;
            }

            if (comEdit.Data.CompanyName != requestDto.Name && await _context.Companies.AnyAsync(e => e.Name == requestDto.Name && e.State == 1))
            {
                response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                return response;
            }

            if (comEdit.Data.UserCompany.Count != 0 && requestDto.State == 0)
            {
                response.Message = ApplicationMessage.MESSAGE_UPDATE_INACTIVE;
                return response;
            }

            try
            {
                var company = _mapper.Map<Company>(requestDto);
                company.Id = companyId;

                response.Data = await _unitOfWork.Company.EditAsync(company);
                response.IsSuccess = response.Data;
                response.Message = response.Data
                    ? ApplicationMessage.MESSAGE_UPDATE
                    : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }


        public async Task<BaseResponse<bool>> RemoveCompany(int companyId)
        {
            var response = new BaseResponse<bool>();

            try
            {

                if (companyId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var community = await CompanyById(companyId);

                if (community.Data == null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.Company.RemoveAsync(companyId);
                response.IsSuccess = response.Data;
                response.Message = response.Data
                    ? ApplicationMessage.MESSAGE_DELETE
                    : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }


        public async Task<BaseResponse<CompanyResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<CompanyResponseDto>();

            try
            {
                var community = await _unitOfWork.Company.GetByNameAsync(name);

                if (community.Any())
                {
                    response.IsSuccess = true;
                    response.Message = ApplicationMessage.MESSAGE_EXISTS;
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
        public async Task<BaseResponse<bool>> RecoverDeletedCompany(int companyId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var company = await CompanyById(companyId);

                if (company.Data == null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                }
                else
                {
                    response.Data = await _unitOfWork.Company.RecoverDeleteAsync(companyId);
                    response.IsSuccess = response.Data;
                    response.Message = response.Data
                        ? ApplicationMessage.MESSAGE_ACTIVATE
                        : ApplicationMessage.MESSAGE_FAILED;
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


    }
}
