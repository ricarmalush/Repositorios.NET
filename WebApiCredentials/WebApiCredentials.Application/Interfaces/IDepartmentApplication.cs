using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Department.Request;
using WebApiCredentials.Application.Dtos.Department.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IDepartmentApplication
    {
        Task<BaseResponse<IEnumerable<DepartmentResponseDto>>> ListDepartments(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectDepartments();
        Task<BaseResponse<DepartmentResponseDto>> DepartmentById(int departmentId);
        Task<BaseResponse<DepartmentResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterDepartment(DepartmentRequestDto requestDto);
        Task<BaseResponse<bool>> EditDepartment(int departmentId, DepartmentRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveDepartment(int departmentId);
        Task<BaseResponse<bool>> RecoverDeletedDepartment(int departmentId);
    }
}
