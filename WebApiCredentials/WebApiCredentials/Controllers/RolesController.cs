using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Roles.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRolesAplication _rolesApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public RolesController(IRolesAplication rolesApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _rolesApplication = rolesApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListRoles([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _rolesApplication.ListRoles(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsRoles();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectRoles()
        {
            var response = await _rolesApplication.ListSelectRoles();
            return Ok(response);
        }

        [HttpGet("{roleId:int}")]
        public async Task<IActionResult> RoleById(int roleId)
        {
            var response = await _rolesApplication.RoleById(roleId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterRole([FromBody] RoleRequestDto requestDto)
        {
            var response = await _rolesApplication.RegisterRoles(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{roleId:int}")]
        public async Task<IActionResult> EditRole(int roleId, [FromBody] RoleRequestDto requestDto)
        {
            var response = await _rolesApplication.EditRole(roleId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{roleId:int}")]
        public async Task<IActionResult> RemoveRole(int roleId)
        {
            var response = await _rolesApplication.RemoveRole(roleId);
            return Ok(response);
        }

        [HttpPut("Activate/{roleId:int}")]
        public async Task<IActionResult> ActivateRole(int roleId)
        {
            var response = await _rolesApplication.RecoverDeletedRole(roleId);
            return Ok(response);
        }
    }
}


