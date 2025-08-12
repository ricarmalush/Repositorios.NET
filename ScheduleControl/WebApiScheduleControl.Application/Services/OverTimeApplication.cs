using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Dtos.OverTime.Request;
using WebApiScheduleControl.Application.Dtos.OverTime.Response;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Validators;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;

namespace WebApiScheduleControl.Application.Services
{
    public class OverTimeApplication : IOverTimeApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthApplication _authApplication;
        private readonly SigningValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiScheduleControlContext _context;

        public OverTimeApplication(IUnitOfWork unitOfWork, 
                                   IMapper mapper, 
                                   IAuthApplication authApplication, 
                                   SigningValidator validationRules, 
                                   IOrderingQuery orderingQuery, 
                                   ApiScheduleControlContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authApplication = authApplication;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public Task<BaseResponse<bool>> EditOverTime(int overTimeId, OverTimeRequestDto requestDto)
        {
            throw new NotImplementedException();
        }

        public async Task<BaseResponse<IEnumerable<OverTimeResponseDto>>> ListOverTime(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<OverTimeResponseDto>>();

            try
            {
                var over = _unitOfWork.Overtime.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    var idUser = await _authApplication.IdUser(filters.TextFilter);
                    filters.TextFilter = idUser.Id.ToString();
                    over = over.Where(x => x.UserId!.ToString() == filters.TextFilter);
                }


                if (filters.StateFilter is not null)
                    over = over.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    over = over.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                filters.Sort ??= "Id";
                var items = await _orderingQuery.Ordering(filters, over, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await over.CountAsync();
                foreach (var item in over)
                {
                    var user = await _authApplication.GetUser(item.UserId);
                    item.Users.Add(user);
                }

                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<OverTimeResponseDto>>(items);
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
