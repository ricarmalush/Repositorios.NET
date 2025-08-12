using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Community.Request;
using WebApiCredentials.Application.Dtos.Community.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class CommunityApplication : ICommunityApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApiCredentialsContext _context;
        private readonly IMapper _mapper;
        private readonly CommunityValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;

        public CommunityApplication(IUnitOfWork unitOfWork, ApiCredentialsContext context, IMapper mapper, CommunityValidator validationRules, IOrderingQuery orderingQuery)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
        }

        public async Task<BaseResponse<IEnumerable<CommunityResponseDto>>> ListCommunities(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<CommunityResponseDto>>();

            try
            {
                var query = _unitOfWork.Community.GetAllQueryable()
                    .AsNoTracking()
                    .Include(p => p!.Province)
                    .ThenInclude(c => c!.Country)
                    .Select(community => community);

                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    query = filters.NumFilter switch
                    {
                        1 => query.Where(c => c.Province != null && c.Province.Country.Name.Contains(filters.TextFilter)),
                        2 => query.Where(c => c.Province != null && c.Province.Name.Contains(filters.TextFilter)),
                        3 => query.Where(c => c.Name.Contains(filters.TextFilter)),
                        _ => query
                    };
                }

                if (filters.StateFilter is not null)
                    query = query.Where(c => c.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    query = query.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                filters.Sort ??= "Id";

                var orderedQuery = _orderingQuery.Ordering(filters, query, !(bool)filters.Download!);
                var items = await orderedQuery.ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await query.CountAsync();
                response.Data = _mapper.Map<IEnumerable<CommunityResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectCommunities()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var communities = await _unitOfWork.Community.GetAllAsync();

                response.IsSuccess = communities.Any();
                response.Data = response.IsSuccess ? _mapper.Map<IEnumerable<SelectResponse>>(communities) : Enumerable.Empty<SelectResponse>();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<CommunityResponseDto>> CommunityById(int communityId)
        {
            var response = new BaseResponse<CommunityResponseDto>();

            try
            {
                var community = await _context.Communities
                    .AsNoTracking()
                    .Include(p => p!.Province)
                    .ThenInclude(c => c!.Country)
                    .FirstOrDefaultAsync(p => p.Id == communityId);

                response.IsSuccess = community != null;
                response.Data = response.IsSuccess ? _mapper.Map<CommunityResponseDto>(community) : null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<IEnumerable<CommunityByProvinceResponse>>> CommunityByProvince(int provinceId)
        {
            var response = new BaseResponse<IEnumerable<CommunityByProvinceResponse>>();

            try
            {
                var communities = await _context.Communities
                    .AsNoTracking()
                    .Include(p => p.Province)
                    .Where(p => p.Province!.Id == provinceId)
                    .ToListAsync();

                response.IsSuccess = communities.Any();
                response.Data = response.IsSuccess ? _mapper.Map<IEnumerable<CommunityByProvinceResponse>>(communities) : Enumerable.Empty<CommunityByProvinceResponse>();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterCommunity(CommunityRequestDto requestDto)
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
                    return response;
                }

                var community = _mapper.Map<Community>(requestDto);
                response.Data = await _unitOfWork.Community.RegisterAsync(community);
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

        public async Task<BaseResponse<bool>> EditCommunity(int communityId, CommunityRequestDto requestDto)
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

            var comEdit = await CommunityById(communityId);
            if (comEdit.Data is null)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                return response;
            }

            if (comEdit.Data.CommunityName != requestDto.Name &&  await _context.Communities.AnyAsync(e => e.Name == requestDto.Name && e.State == 1))
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                return response;
            }

            var community = _mapper.Map<Community>(requestDto);
            community.Id = communityId;
            response.Data = await _unitOfWork.Community.EditAsync(community);
            response.IsSuccess = response.Data;
            response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_UPDATE : ApplicationMessage.MESSAGE_FAILED;

            return response;
        }

        public async Task<BaseResponse<bool>> RemoveCommunity(int communityId)
        {
            var response = new BaseResponse<bool>();

            try
            {

                if (communityId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var community = await CommunityById(communityId);
                if (community.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedUser = await _unitOfWork.Community.GetAllQueryable()
                    .Include(x => x.Companies).FirstOrDefaultAsync(x => x.Id == communityId);


                if (relatedUser != null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.Community.RemoveAsync(communityId);
                    response.IsSuccess = response.Data;
                    response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_DELETE : ApplicationMessage.MESSAGE_FAILED;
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

        public async Task<BaseResponse<CommunityResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<CommunityResponseDto>();

            try
            {
                var community = await _unitOfWork.Community.GetByNameAsync(name);
                response.IsSuccess = community.Any();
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


        public async Task<BaseResponse<bool>> RecoverDeletedCommunity(int communityId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var community = await CommunityById(communityId);
                if (community.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.Community.RecoverDeleteAsync(communityId);
                response.IsSuccess = response.Data;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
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
