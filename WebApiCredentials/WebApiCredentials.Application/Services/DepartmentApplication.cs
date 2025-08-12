using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Department.Request;
using WebApiCredentials.Application.Dtos.Department.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class DepartmentApplication : IDepartmentApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly DepartmentValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiCredentialsContext _context;

        public DepartmentApplication(IUnitOfWork unitOfWork, IMapper mapper, DepartmentValidator validationRules, IOrderingQuery orderingQuery, ApiCredentialsContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<DepartmentResponseDto>>> ListDepartments(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<DepartmentResponseDto>>();

            try
            {
                var departments = _unitOfWork.Department.GetAllQueryable();

                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            departments = departments.Where(x => x.Name!.Contains(filters.TextFilter));
                            break;
                    }
                }

                if (filters.StateFilter is not null)
                    departments = departments.Where(x => x.State.Equals(filters.StateFilter));

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                    departments = departments.Where(x => x.AuditCreateDate >= Convert.ToDateTime(filters.StartDate) && x.AuditCreateDate <= Convert.ToDateTime(filters.EndDate).AddDays(1));

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, departments, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await departments.CountAsync();
                response.Data = _mapper.Map<IEnumerable<DepartmentResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectDepartments()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var departments = await _unitOfWork.Department.GetAllAsync();

                response.IsSuccess = departments != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<SelectResponse>>(departments);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<DepartmentResponseDto>> DepartmentById(int departmentId)
        {
            var response = new BaseResponse<DepartmentResponseDto>();

            try
            {
                var department = await _unitOfWork.Department.GetByIdAsync(departmentId);

                response.IsSuccess = department != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<DepartmentResponseDto>(department);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterDepartment(DepartmentRequestDto requestDto)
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

                var department = _mapper.Map<Department>(requestDto);
                response.Data = await _unitOfWork.Department.RegisterAsync(department);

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

        public async Task<BaseResponse<bool>> EditDepartment(int departmentId, DepartmentRequestDto requestDto)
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

                var deEdit = await DepartmentById(departmentId);
                if (deEdit.Data is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (deEdit.Data.Name != requestDto.Name && await _context.Departaments.AnyAsync(e => e.Name == requestDto.Name && e.State == 1))
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                if (deEdit.Data.UserCompany.Count != 0 && requestDto.State == 0)
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_INACTIVE;
                    return response;
                }

                var department = _mapper.Map<Department>(requestDto);
                department.Id = departmentId;
                var success = await _unitOfWork.Department.EditAsync(department);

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

        public async Task<BaseResponse<bool>> RemoveDepartment(int departmentId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (departmentId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var documentType = await DepartmentById(departmentId);
                if (documentType.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedDepartment = await _unitOfWork.Department.GetAllQueryable()
                    .AnyAsync(uc => uc.UserCompanies!.Any(d => d.DepartmentId == departmentId));

                if (relatedDepartment)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.Department.RemoveAsync(departmentId);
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

        public async Task<BaseResponse<DepartmentResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<DepartmentResponseDto>();

            try
            {
                var department = await _unitOfWork.Department.GetByNameAsync(name);

                if (department.Any())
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

        public async Task<BaseResponse<bool>> RecoverDeletedDepartment(int departmentId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var department = await DepartmentById(departmentId);

                if (department.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                }
                else
                {
                    response.Data = await _unitOfWork.Role.RecoverDeleteAsync(departmentId);
                    response.IsSuccess = response.Data;
                    response.Message = response.Data ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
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
