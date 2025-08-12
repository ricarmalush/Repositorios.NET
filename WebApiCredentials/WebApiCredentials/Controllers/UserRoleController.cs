using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.UserRole.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Services;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleApplication _userRoleApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public UserRoleController(IUserRoleApplication userRoleApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _userRoleApplication = userRoleApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListUserRole([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _userRoleApplication.ListUserRole(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsUserRole();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectUserRole()
        {
            var response = await _userRoleApplication.ListSelectUserRoles();
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterUserRole([FromBody] UserRoleRequestDto requestDto)
        {
            var response = await _userRoleApplication.RegisterUserRole(requestDto);
            return Ok(response);
        }

        [HttpGet("{userRoleId:int}")]
        public async Task<IActionResult> UserRoleById(int userRoleId)
        {
            var response = await _userRoleApplication.UserRoleById(userRoleId);
            return Ok(response);
        }

        [HttpPut("Edit/{userRoleId:int}")]
        public async Task<IActionResult> EditUser(int userRoleId, [FromBody] UserRoleRequestDto requestDto)
        {
            var response = await _userRoleApplication.EditUserRole(userRoleId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{userRoleId:int}")]
        public async Task<IActionResult> RemoveUser(int userRoleId)
        {
            var response = await _userRoleApplication.RemoveUserRole(userRoleId);
            return Ok(response);
        }

        [HttpPut("Activate/{userRoleId:int}")]
        public async Task<IActionResult> ActivateRole(int userRoleId)
        {
            var response = await _userRoleApplication.RecoverDeletedUserRole(userRoleId);
            return Ok(response);
        }
    }
}
