using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Dtos.Vacation.Request;
using WebApiScheduleControl.Application.Dtos.Vacation.Response;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Validators;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Services
{
    public class VacationApplication : IVacationApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthApplication _authApplication;
        private readonly VacationValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiScheduleControlContext _context;

        public VacationApplication(IUnitOfWork unitOfWork, IMapper mapper, IAuthApplication authApplication, VacationValidator validationRules, IOrderingQuery orderingQuery, ApiScheduleControlContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authApplication = authApplication;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<VacationResponseDto>>> ListVacations(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<VacationResponseDto>>();

            try
            {
                var vacation = _unitOfWork.Vacation.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    var idUser = await _authApplication.IdUser(filters.TextFilter);
                    filters.TextFilter = idUser.Id.ToString();
                    vacation = vacation.Where(x => x.UserId!.ToString() == filters.TextFilter);
                }


                if (filters.StateFilter is not null)
                    vacation = vacation.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    vacation = vacation.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                filters.Sort ??= "Id";

                var items = await _orderingQuery.Ordering(filters, vacation, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                foreach (var item in vacation)
                {
                    var user = await _authApplication.GetUser(item.UserId);
                    item.Users.Add(user);
                }
                response.TotalRecords = await vacation.CountAsync();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<VacationResponseDto>>(items);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<VacationResponseDto>> VacationById(int vacationId)
        {
            var response = new BaseResponse<VacationResponseDto>();

            try
            {
                var vaca = await _context.Vacations.FirstOrDefaultAsync(x => x.Id == vacationId && x.AuditDeleteDate == null && x.State == 1);

                if (vaca is null)
                    response.Message = ApplicationMessage.MESSAGE_ELEMENT_NULL;
                else
                {
                    response.IsSuccess = vaca != null;

                    var user = await _authApplication.GetUser(vaca!.UserId);
                    vaca.Users.Add(user);

                    response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    response.Data = _mapper.Map<VacationResponseDto>(vaca);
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
        public async Task<BaseResponse<VacationResponseDto>> GetByVacations(VacationRequestDto requestDto)
        {
            var response = new BaseResponse<VacationResponseDto>();

            try
            {
                var vacaExist = await _context.Vacations
                    .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId && x.StartDate == requestDto.StartDate &&
                                         x.EndDate == requestDto.EndDate && x.State == 1);

                response.IsSuccess = vacaExist != null;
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
        public async Task<BaseResponse<bool>> RegisterVacation(VacationRequestDto requestDto)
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
                // Verifica si ya ha solicitado vacaciones repetidas

                var vacacionesRepetidas = await _context.Vacations
                    .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId &&
                                              x.StartDate <= requestDto.EndDate &&
                                              x.EndDate >= requestDto.StartDate &&
                                              x.State == 1 &&
                                              x.AuditCreateDate.Year == DateTime.Now.Year);

                if (vacacionesRepetidas != null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_DOUBLE_VACATIONS;
                    WatchLogger.Log(ApplicationMessage.MESSAGE_DOUBLE_VACATIONS);
                    return response;
                }

                var vacation = _mapper.Map<Vacation>(requestDto);

                response.Data = await _unitOfWork.Vacation.RegisterAsync(vacation);

                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_SAVE_PENDING : ApplicationMessage.MESSAGE_FAILED;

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

        public async Task<BaseResponse<bool>> EditVacation(int vacationId, VacationRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();
            Vacation? vacation = null;

            try
            {
                if (requestDto.Status == StatusTypes.Aprobado)
                {
                    // Obtener los días festivos del rango solicitado
                    var festiveDays = await GetFestiveDaysAsync(requestDto.StartDate, requestDto.EndDate);

                    // Calcular los días disfrutados directamente
                    int diasDisfrutados = DiasSolicitadosVacaciones(requestDto.StartDate, requestDto.EndDate, festiveDays);

                    // Obtener los días disponibles del usuario
                    var diasADisfrutar = await _context.AnnualLeaveBalances
                                                       .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId && x.State == 1)
                                                       .ContinueWith(task => task.Result?.DaysAvailable ?? 0);

                    int diasPendientes = diasADisfrutar - diasDisfrutados;

                    // Validación
                    var validationResult = await _validationRules.ValidateAsync(requestDto);
                    if (!validationResult.IsValid)
                    {
                        response.IsSuccess = false;
                        response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                        response.Errors = validationResult.Errors;
                        return response;
                    }

                    // Mapear y actualizar la entidad Vacation
                    vacation = _mapper.Map<Vacation>(requestDto);
                    vacation.PendingDays = diasPendientes;
                    vacation.DaysEnjoned = diasDisfrutados;
                    vacation.Id = vacationId;

                    response.Data = await _unitOfWork.Vacation.EditAsync(vacation);
                    response.IsSuccess = response.Data;
                    response.Message = ApplicationMessage.MESSAGE_VACATION_APPROVED;
                }

                if (requestDto.Status == StatusTypes.Rechazdo)
                {
                    // Rechazar la solicitud de vacaciones
                    response.IsSuccess = true;
                    requestDto.State = 0;
                    vacation = _mapper.Map<Vacation>(requestDto);
                    vacation.Id = vacationId;
                    vacation.AuditDeleteDate = DateTime.UtcNow;
                    vacation.AuditDeleteUser = requestDto.UserId;
                    response.Data = await _unitOfWork.Vacation.EditAsync(vacation);

                    // Actualizar las vacaciones pendientes
                    int totalDiasDisfrutados = await CalculateTotalDaysEnjoyed(requestDto.UserId);
                    var annualLeaveBalance = await _context.AnnualLeaveBalances
                                                           .AsNoTracking()
                                                           .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId);
                    var approvedVacations = await _context.Vacations
                                                          .AsNoTracking()
                                                          .Where(x => x.Status == StatusTypes.Aprobado && x.State == 1)
                                                          .ToListAsync();

                    await UpdateApprovedVacations(approvedVacations, requestDto.UserId, annualLeaveBalance!.DaysAvailable, totalDiasDisfrutados);

                    response.Message = ApplicationMessage.MESSAGE_VACATION_REJECTED;
                    return response;
                }

                // Modificar solo las fechas de inicio y fin
                if (requestDto.Status == StatusTypes.Pendiente)
                {
                    response.IsSuccess = true;
                    vacation = _mapper.Map<Vacation>(requestDto);
                    vacation.Id = vacationId;
                    vacation.StartDate = requestDto.StartDate;
                    vacation.EndDate = requestDto.EndDate;

                    response.Data = await _unitOfWork.Vacation.EditAsync(vacation);
                    response.Message = ApplicationMessage.MESSAGE_VACATION_DAYS_MODIFIED;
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

        public async Task<BaseResponse<bool>> RemoveVacation(int vacationId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (vacationId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                response.Data = await _unitOfWork.Vacation.RemoveAsync(vacationId);
                response.IsSuccess = response.Data;


                var UserId = await _context.Vacations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == vacationId);

                //Una vez eliminado se reestablecen los valores
                Vacation requestDto = new Vacation
                {
                    Id = vacationId,
                    UserId = UserId!.UserId,
                    Status = StatusTypes.Rechazdo,
                    AuditDeleteUser = UserId!.UserId,
                    AuditDeleteDate = DateTime.UtcNow,
                    PendingDays = 0,
                    DaysEnjoned = 0,
                };

                _context.Vacations.Update(requestDto);
                await _context.SaveChangesAsync();


                if (UserId != null)
                {
                    int totDiasDisfrutados = await CalculateTotalDaysEnjoyed(UserId.UserId);

                    _context.Vacations.Update(requestDto);
                    await _context.SaveChangesAsync();

                    var totAprobados = await _context.Vacations.AsNoTracking().Where(x => x.Status == StatusTypes.Aprobado && x.State == 1).ToListAsync();
                    var Annual = await _context.AnnualLeaveBalances.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == UserId.UserId);

                    //private async Task UpdateApprovedVacations(List<Vacation> approvedVacations, int userId, int annualDaysAvailable, int totalDaysEnjoyed)
                    await UpdateApprovedVacations(totAprobados, UserId.UserId, Annual!.DaysAvailable, totDiasDisfrutados);
                }

                response.Message = response.Data ? ApplicationMessage.MESSAGE_DELETE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RecoverDeletedVacation(int vacationId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var vaca = await _context.Vacations.FirstOrDefaultAsync(x => x.Id == vacationId && x.AuditDeleteDate != null);
                if (vaca is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.Vacation.RecoverDeleteAsync(vacationId);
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


        #region Métodos Privados

        #region Este método para calcular la cantidad de días hábiles (días de semana) entre dos fechas dadas, excluyendo los fines de semana (sábados y domingos).        
        private static int DiasSolicitadosVacaciones(DateTime fechaInicio, DateTime fechaFin, List<DateTime> diasFestivos)
        {
            int dias = 0;

            for (DateTime dia = fechaInicio; dia <= fechaFin; dia = dia.AddDays(1))
            {
                // Excluir sábados, domingos y festivos
                if (dia.DayOfWeek != DayOfWeek.Saturday &&
                    dia.DayOfWeek != DayOfWeek.Sunday &&
                    !diasFestivos.Contains(dia.Date))
                {
                    dias++;
                }
            }

            return dias;
        }

        #endregion

        #region Este método sirve para calcular la cantidad de días festivos entre dos fechas especificadas

        private static int CalculaDiasFestivos(DateTime fechaInicio, DateTime fechaFin, List<DateTime> diasFestivos)
        {
            // Filtrar los días festivos que están entre las fechas especificadas y no son fines de semana
            var festivosEnRango = diasFestivos
                .Where(d => d >= fechaInicio && d <= fechaFin && d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
                .ToList();

            return festivosEnRango.Count;
        }

        private async Task<int> CalculateTotalDaysEnjoyed(int userId)
        {
            return await _context.Vacations
                .Where(x => x.UserId == userId
                            && x.AuditCreateDate.Year == DateTime.UtcNow.Year
                            && x.State == 1
                            && x.Status == StatusTypes.Aprobado)
                .SumAsync(v => v.DaysEnjoned);
        }
      
        private async Task UpdateApprovedVacations(List<Vacation> approvedVacations, int userId, int annualDaysAvailable, int totalDaysEnjoyed)
        {
            int pendingDays = annualDaysAvailable - totalDaysEnjoyed;

            foreach (var approvedVacation in approvedVacations)
            {
                // Calcular días disfrutados para este rango de vacaciones
                int diasSolicitados = DiasSolicitadosVacaciones(
                    approvedVacation.StartDate,
                    approvedVacation.EndDate,
                    await GetFestiveDaysAsync(approvedVacation.StartDate, approvedVacation.EndDate)
                );

                // Actualizar datos de la vacación
                approvedVacation.DaysEnjoned = diasSolicitados;
                approvedVacation.PendingDays = pendingDays - diasSolicitados;

                _context.Vacations.Update(approvedVacation);
                await _context.SaveChangesAsync();
            }
        }

        private async Task<List<DateTime>> GetFestiveDaysAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Holidays
                .Where(h => h.HolidayDate >= startDate && h.HolidayDate <= endDate)
                .Select(h => h.HolidayDate)
                .ToListAsync();
        }

        #endregion

        #endregion Métodos Privados
    }
}
