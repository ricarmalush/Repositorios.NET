using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Dtos.SigningUp.Request;
using WebApiScheduleControl.Application.Dtos.SigningUp.Response;
using WebApiScheduleControl.Application.Helpers;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Validators;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;
using WebApiScheduleControl.Utilities.Static;


namespace WebApiScheduleControl.Application.Services
{
    public class SigningUpApplication : ISigningUpApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthApplication _authApplication;
        private readonly SigningValidator _validationRules;
        private readonly SigningAppValidator _validationAppRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiScheduleControlContext _context;

        public SigningUpApplication(
                        IUnitOfWork unitOfWork,
                        IMapper mapper,
                        IAuthApplication authApplication,
                        SigningValidator validationRules,
                        SigningAppValidator validationAppRules,
                        IOrderingQuery orderingQuery,
                        ApiScheduleControlContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authApplication = authApplication;
            _validationRules = validationRules;
            _validationAppRules = validationAppRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<SigningUpResponseDto>>> ListSigning(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<SigningUpResponseDto>>();

            try
            {
                var signing = _unitOfWork.SigningUp.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    var idUser = await _authApplication.IdUser(filters.TextFilter);
                    filters.TextFilter = idUser.Id.ToString();
                    signing = signing.Where(x => x.UserId!.ToString() == filters.TextFilter);
                }


                if (filters.StateFilter is not null)
                    signing = signing.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    signing = signing.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                filters.Sort ??= "Id";
                var items = await _orderingQuery.Ordering(filters, signing, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await signing.CountAsync();
                foreach (var item in signing)
                {
                    var user = await _authApplication.GetUser(item.UserId);                                                         
                    var proCom = await _authApplication.GetProvice_Community_Name(item.ProvinceId, item.CommunityId);
                    user.Province = proCom.Province;
                    user.Community = proCom.Community;
                    item.Users.Add(user);
                }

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

        public async Task<BaseResponse<SigningUpResponseDto>> SigningById(int SigningId)
        {
            var response = new BaseResponse<SigningUpResponseDto>();

            try
            {
                var signing = await _unitOfWork.SigningUp.GetByIdAsync(SigningId);

                if (signing != null)
                {
                    var result = await _authApplication.GetProvice_Community_Name(signing.ProvinceId, signing.CommunityId);

                    response.IsSuccess = signing != null;
                    response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    response.Data = _mapper.Map<SigningUpResponseDto>(signing);
                    response.Data.Province = result.Province;
                    response.Data.Community = result.Community;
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

        public async Task<BaseResponse<bool>> RegisterSigning(SigningUpRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            // Verifica si ya ha fichado repetidas
            var fichajesRepetidas = await _context.SigningUps
                .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId &&
                                          x.SigningDateTime.Date == requestDto.SigningDateTime.Date && x.State == 1 &&
                                          x.Type == requestDto.Type &&
                                          x.AuditCreateDate.Year == DateTime.Now.Year);

            if (fichajesRepetidas != null)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_SIGNING_REPEAT;
                WatchLogger.Log(ApplicationMessage.MESSAGE_SIGNING_REPEAT);
                return response;
            }


            // Llamar a la función con el nuevo tipo de dato
            var (isValid, message, suggestedType, record) = ValidateAndSuggestSigningSequence(requestDto);


            if (record == 6)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_SIGNING_COMPLETE;
                WatchLogger.Log(ApplicationMessage.MESSAGE_SIGNING_COMPLETE);
                return response;
            }

            try
            {
                await ValidationHelper.HandleValidationResult(_validationRules, requestDto);

                ValidationHelper.CreateValidationResponse<SigningUpRequestDto>(isValid, message, record);

                var province = requestDto.Province ?? string.Empty;
                var community = requestDto.Community ?? string.Empty;
                var street = requestDto.Street ?? string.Empty;
                var longlat = await MapBox.GetLongLatAsync(province, community, street);

                var signingUp = _mapper.Map<SigningUp>(requestDto);

                signingUp = new SigningUp
                {
                    Id = signingUp.Id,
                    UserId = requestDto.UserId,
                    SigningDateTime = requestDto.SigningDateTime,
                    Type = suggestedType,
                    State = 1,
                    ProvinceId = requestDto.ProvinceId,
                    CommunityId = requestDto.CommunityId,
                    Latitude = longlat.Latitude,
                    Longitude = longlat.Longitude,
                    ClockCreateBy = requestDto.ClockCreateBy,
                    Street = requestDto.Street,
                    Cause = requestDto.Cause,
                };

                response.Data = await _unitOfWork.SigningUp.RegisterAsync(signingUp);

                //Actualiza la Fecha AuditCreateDate a la fecha que se ha fichado
                signingUp.AuditCreateDate = requestDto.SigningDateTime;
                _context.SigningUps.Update(signingUp);
                _context.SaveChanges();

                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_SAVE : ApplicationMessage.MESSAGE_FAILED;

                requestDto.SigningId = signingUp.Id;
                if (suggestedType == "EndDay")
                    await SaveOvertimeHours(requestDto);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse<bool>> EditSigning(int SigningId, SigningUpRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                // Validar si existe el registro de fichaje
                var existingSigning = await SigningById(SigningId);
                if (existingSigning.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                // Actualizar datos del registro de fichaje
                var signingUp = _mapper.Map<SigningUp>(requestDto);
                signingUp.Id = SigningId;
                signingUp.State = 1;
                signingUp.AuditCreateDate = requestDto.SigningDateTime;
                signingUp.Latitude = existingSigning.Data.Latitude;
                signingUp.Longitude = existingSigning.Data.Longitude;

                _context.SigningUps.Update(signingUp);
                await _context.SaveChangesAsync();

                // Recalcular las horas extras y actualizar si es necesario
                var records = await _context.SigningUps
                    .Where(r => r.UserId == requestDto.UserId && r.SigningDateTime.Date == requestDto.SigningDateTime.Date)
                    .OrderBy(r => r.SigningDateTime)
                    .ToListAsync();

                if (!records.Any())
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_NO_RECORDS;
                    return response;
                }

                double updatedOvertimeHours = CalculateOvertime(records);

                var existingOvertime = await _context.Overtime
                    .FirstOrDefaultAsync(o =>
                        o.UserId == requestDto.UserId &&
                        o.Date == requestDto.SigningDateTime.Date);

                if (existingOvertime != null)
                {
                    // Actualizar el registro existente
                    signingUp.AuditCreateUser = requestDto.UserId;
                    existingOvertime.Hours = updatedOvertimeHours;

                    if (existingOvertime.Hours == 0)
                    {
                        existingOvertime.State = 0; //Si se modifica la hora sin horas extras, no se muestra la hora(as) extras
                        existingOvertime.Reason = ApplicationMessage.MESSAGE_OVERTIME_MODIFY;
                    }                        
                    else
                    {
                        existingOvertime.State = 1;//Si se modifica la hora con extras Se muestra la hora(as) extras.
                        existingOvertime.Reason = ApplicationMessage.MESSAGE_UPDATE_OVERTIME;
                    }
                        
                    _context.Overtime.Update(existingOvertime);
                    await _context.SaveChangesAsync();
                }

                response.IsSuccess = true;
                response.Message = ApplicationMessage.MESSAGE_UPDATE;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RemoveSigning(int SigningId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (SigningId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                //1- Buscamos el Id del usuario
                var userId = _context.SigningUps.FirstOrDefault(x => x.Id == SigningId);
                response.Data = await _unitOfWork.SigningUp.RemoveAsync(SigningId);

                var overTime = await _context.Overtime.FirstOrDefaultAsync(x => x.SigningUpId == SigningId);
                await _unitOfWork.Overtime.RemoveAsync(overTime!.Id);

                response.IsSuccess = response.Data;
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

        public async Task<BaseResponse<List<SelectAccessPointResponseDto>>> SelectAccessPoint(AccessPointSelectRequestDto requestDto)
        {
            var response = new BaseResponse<List<SelectAccessPointResponseDto>>();

            try
            {
                var startDate = requestDto.StartDate!.Value.Date;
                var endDate = requestDto.EndDate!.Value.Date.AddDays(1).AddTicks(-1);

                var accessPoints = await _context.SigningUps
                    .Where(x => x.SigningDateTime >= startDate
                                && x.SigningDateTime <= endDate
                                && x.UserId == requestDto.UserId
                                && x.State == 1)
                .ToListAsync();

                response.TotalRecords = accessPoints.Count;
                response.Data = _mapper.Map<List<SelectAccessPointResponseDto>>(accessPoints);
                response.IsSuccess = accessPoints.Any();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : string.Empty;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<AccessPointResponseDto>> GetAccessPoint(AccessPointRequestDto requestDto)
        {
            var response = new BaseResponse<AccessPointResponseDto>();

            try
            {
                var accessPoints = await _context.SigningUps
                        .FirstOrDefaultAsync(x => x.Id >= requestDto.SigningUpId
                                    && x.State == 1);

                var user = await _authApplication.GetUser(accessPoints!.UserId);

                response.Data = _mapper.Map<AccessPointResponseDto>(accessPoints);
                response.Data.Users.Add(new User
                {
                    Name = user.Name,
                    LastName1 = user.LastName1
                });
                response.IsSuccess = true;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : string.Empty;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }


        public (bool isValid, string message, string suggestedType, int records) ValidateAndSuggestSigningSequence(SigningUpRequestDto requestDto)
        {
            // Obtener la lista filtrada
            var signingsToday = _context.SigningUps
                .Where(f => f.UserId == requestDto.UserId &&
                            f.SigningDateTime.Date == requestDto.SigningDateTime.Date &&
                            f.State == 1 &&
                            f.SigningDateTime.Year == DateTime.Now.Year)
                .OrderByDescending(f => f.SigningDateTime)  // Ordenar por fecha en orden descendente
                .ToList();

            // Obtener el último registro (que es el primero en la lista ordenada)
            var lastSigningFromList = signingsToday.FirstOrDefault();

            var record = signingsToday.Count;

            bool isValid = false;
            string suggestedType = string.Empty;
            string message = string.Empty;

            if (lastSigningFromList == null)
            {
                // No hay fichajes hoy; se espera un fichaje de entrada.
                suggestedType = SigningType.Entrance;
                message = ApplicationMessage.MESSAGE_SIGNING_ENTRANCE_OK;
            }
            else
            {
                // Definir el tipo de fichaje esperado basado en el último fichaje
                switch (lastSigningFromList.Type)
                {
                    case SigningType.Entrance:
                        suggestedType = SigningType.LunchBreak;
                        message = ApplicationMessage.MESSAGE_SIGNING_LUNCH_BREAK_OK;
                        break;

                    case SigningType.LunchBreak:
                        suggestedType = SigningType.ReturnLunch;
                        message = ApplicationMessage.MESSAGE_SIGNING_RETURN_LUNCH_OK;
                        break;

                    case SigningType.ReturnLunch:
                        suggestedType = SigningType.FoodBreak;
                        message = ApplicationMessage.MESSAGE_SIGNING_FOOD_BREAK_OK;
                        break;
                    case SigningType.FoodBreak:
                        suggestedType = SigningType.ReturnFood;
                        message = ApplicationMessage.MESSAGE_SIGNING_RETURN_FOOD_OK;
                        break;
                    case SigningType.ReturnFood:
                        suggestedType = SigningType.EndDay;
                        message = ApplicationMessage.MESSAGE_SIGNING_END_DAY_OK;
                        break;

                    default:
                        isValid = false;
                        suggestedType = SigningType.Entrance;
                        message = ApplicationMessage.MESSAGE_SIGNING_COMPLETE;
                        return (isValid, message, suggestedType, record);
                }

                // Validar si el nuevo fichaje (aún no recibido como parámetro) es válido
                isValid = true;
            }

            return (isValid, message, suggestedType, record);
        }

        #region Métodos para la APP
        public async Task<EstadoJornada> GetActualState(int UserId)
        {
            var estadoStr = await _context.SigningUps
                                          .Where(e => e.UserId == UserId && e.State == 1)
                                          .OrderByDescending(e => e.AuditCreateDate)
                                          .Select(e => e.Type)
                                          .FirstOrDefaultAsync(); // Obtiene el último registro

            // Devuelve EstadoJornada.NoIniciada si no hay registros o si la conversión falla
            if (string.IsNullOrEmpty(estadoStr) || !Enum.TryParse(estadoStr, out EstadoJornada estado))
                return EstadoJornada.NoIniciada;

            return estado; // Devuelve el estado si es válido
        }

        public async Task<BaseResponse<bool>> SaveOvertimeHours(SigningUpRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                // Validar datos del request
                if (requestDto?.UserId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_INVALID_REQUEST;
                    return response;
                }

                // Obtener los registros de fichaje del usuario para la fecha especificada
                var records = await _context.SigningUps
                    .Where(r => r.UserId == requestDto!.UserId && r.SigningDateTime.Date == requestDto.SigningDateTime.Date && r.State == (int)(StateTypes.Active))
                    .OrderBy(r => r.SigningDateTime)
                    .ToListAsync();

                if (!records.Any())
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_NO_RECORDS;
                    return response;
                }

                // Calcular las horas extras
                double overtimeHours = CalculateOvertime(records);

                // Verificar si ya existe un registro de horas extras
                var existingOvertime = await _context.Overtime
                    .FirstOrDefaultAsync(o =>
                        o.UserId == requestDto!.UserId &&
                        o.Date == requestDto.SigningDateTime &&
                        o.State == (int)(StateTypes.Active));

                if (existingOvertime != null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_OVERTIME_EXIST;
                    return response;
                }

                // Registrar nuevas horas extras
                OverTime newOvertime = new OverTime
                {
                    UserId = requestDto!.UserId,
                    Date = requestDto.SigningDateTime,
                    AuditCreateUser = requestDto!.UserId,
                    AuditCreateDate = requestDto!.SigningDateTime,
                    Hours = overtimeHours,
                    SigningUpId = requestDto.SigningId,
                    Reason = ApplicationMessage.MESSAGE_REGISTER_OVERTIME,
                    State = 1
                };
                await _context.Overtime.AddAsync(newOvertime);
                await _context.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = ApplicationMessage.MESSAGE_OVERTIME_REGISTER;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        private double CalculateOvertime(List<SigningUp> records)
        {

            // Validar que la lista no sea nula ni vacía
            if (records == null || records.Count == 0)
                return 0;

            // Buscar el primer registro de tipo "Entrance" y "EndDay"
            var entranceRecord = records.FirstOrDefault(r => r.Type == "Entrance");
            var endOfDayRecord = records.FirstOrDefault(r => r.Type == "EndDay");

            DateTime day = entranceRecord!.SigningDateTime.Date;
            DayOfWeek dayOfWeek = day.DayOfWeek;

            // Configurar la hora de salida estándar
            DateTime standardEndOfDay = dayOfWeek == DayOfWeek.Friday
                ? day.AddHours(15) // Viernes: 15:00
                : day.AddHours(18); // Lunes a Jueves: 18:00

            // Calcular las horas extras
            double totalWorkedSeconds = (endOfDayRecord!.SigningDateTime - entranceRecord.SigningDateTime).TotalSeconds;
            double totalWorkedHours = totalWorkedSeconds / 3600; // Convertir a horas

            double overtimeHours = 0;
            if (endOfDayRecord.SigningDateTime > standardEndOfDay)
            {
                double overtimeSeconds = (endOfDayRecord.SigningDateTime - standardEndOfDay).TotalSeconds;
                overtimeHours = overtimeSeconds / 3600;
            }

            return overtimeHours;
        }

    }
    #endregion
}



