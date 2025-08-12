using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Country.Request;
using WebApiCredentials.Application.Dtos.Department.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentApplication _departmentapplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public DepartmentsController(IDepartmentApplication departmentapplication, IGenerateExcelApplication generateExcelApplication)
        {
            _departmentapplication = departmentapplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListDepartment([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _departmentapplication.ListDepartments(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsDepartments();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectDepartments()
        {
            var response = await _departmentapplication.ListSelectDepartments();
            return Ok(response);
        }

        [HttpGet("{departmentId:int}")]
        public async Task<IActionResult> DepartmentById(int departmentId)
        {
            var response = await _departmentapplication.DepartmentById(departmentId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterDepartment([FromBody] DepartmentRequestDto requestDto)
        {
            var response = await _departmentapplication.RegisterDepartment(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{departmentId:int}")]
        public async Task<IActionResult> EditDepartment(int departmentId, [FromBody] DepartmentRequestDto requestDto)
        {
            var response = await _departmentapplication.EditDepartment(departmentId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{departmentId:int}")]
        public async Task<IActionResult> RemoveDepartment(int departmentId)
        {
            var response = await _departmentapplication.RemoveDepartment(departmentId);
            return Ok(response);
        }

        [HttpPut("Activate/{departmentId:int}")]
        public async Task<IActionResult> ActivateDepartment(int departmentId)
        {
            var response = await _departmentapplication.RecoverDeletedDepartment(departmentId);
            return Ok(response);
        }
    }
}

