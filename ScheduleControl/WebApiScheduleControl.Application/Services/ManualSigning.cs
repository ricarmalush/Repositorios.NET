using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Dtos.SigningUp.Request;
using WebApiScheduleControl.Application.Dtos.SigningUp.Response;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Validators;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;

namespace WebApiScheduleControl.Application.Services
{
    public class ManualSigning : IManualSigning
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthApplication _authApplication;
        private readonly SigningValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiScheduleControlContext _context;

        public ManualSigning(IUnitOfWork unitOfWork, IMapper mapper, IAuthApplication authApplication, SigningValidator validationRules, IOrderingQuery orderingQuery, ApiScheduleControlContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authApplication = authApplication;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<SigningUpResponseDto>>> ListSigningUp(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<SigningUpResponseDto>>();

            try
            {
                var signingUp = _unitOfWork.SigningUp.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    var idUser = await _authApplication.IdUser(filters.TextFilter);
                    filters.TextFilter = idUser.Id.ToString();
                    signingUp = signingUp.Where(x => x.UserId!.ToString() == filters.TextFilter);
                }


                if (filters.StateFilter is not null)
                    signingUp = signingUp.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    signingUp = signingUp.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                filters.Sort ??= "Id";

                var items = await _orderingQuery.Ordering(filters, signingUp, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                foreach (var item in signingUp)
                {
                    var user = await _authApplication.GetUser(item.UserId);
                    item.Users.Add(user);
                }
                response.TotalRecords = await signingUp.CountAsync();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<SigningUpResponseDto>>(items);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<SigningUpResponseDto>> GetBySigningUp(SigningUpRequestDto requestDto)
        {
            var response = new BaseResponse<SigningUpResponseDto>();

            try
            {
                var signingExist = await _context.SigningUps
                    .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId && x.SigningDateTime == requestDto.SigningDateTime && x.State == 1);

                response.IsSuccess = signingExist != null;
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

        public async Task<BaseResponse<SigningUpResponseDto>> SigningUpById(int signingId)
        {
            var response = new BaseResponse<SigningUpResponseDto>();

            try
            {
                var signingUp = await _context.Vacations.FirstOrDefaultAsync(x => x.Id == signingId && x.AuditDeleteDate == null && x.State == 1);

                if (signingUp is null)
                    response.Message = ApplicationMessage.MESSAGE_ELEMENT_NULL;
                else
                {
                    response.IsSuccess = signingUp != null;

                    var user = await _authApplication.GetUser(signingUp!.UserId);
                    signingUp.Users.Add(user);

                    response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    response.Data = _mapper.Map<SigningUpResponseDto>(signingUp);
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

        public async Task<BaseResponse<bool>> RegisterSigningUp(SigningUpRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var validationResult = await _validationRules.ValidateAsync(requestDto);
                if (!validationResult.IsValid)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                    response.Errors = validationResult.Errors;
                    WatchLogger.Log(ApplicationMessage.MESSAGE_VALIDATE);
                    return response;
                }

                // Verifica si ya ha solicitado fichajes repetidas
                var repeatSigning = await _context.SigningUps
                    .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId &&
                                              x.SigningDateTime <= requestDto.SigningDateTime &&
                                              x.State == 1 &&
                                              x.AuditCreateDate.Year == DateTime.Now.Year);

                if (repeatSigning != null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_SIGNING_REPEAT;
                    WatchLogger.Log(ApplicationMessage.MESSAGE_SIGNING_REPEAT);
                    return response;
                }

                var signingUp = _mapper.Map<SigningUp>(requestDto);

                response.Data = await _unitOfWork.SigningUp.RegisterAsync(signingUp);

                var hours = await _authApplication.GetUser(requestDto.UserId);

                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_SAVE : ApplicationMessage.MESSAGE_FAILED;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
                WatchLogger.Log(ex.Message);
                return response;
            }
            return response;
        }

        public Task<BaseResponse<bool>> EditSigningUp(int signingId, SigningUpRequestDto requestDto)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse<bool>> RemoveSigningUp(int signingId)
        {
            throw new NotImplementedException();
        }

        
    }
}
