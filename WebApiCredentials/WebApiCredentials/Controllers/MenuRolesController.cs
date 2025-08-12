using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.MenuRole.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MenuRolesController : ControllerBase
    {
        private readonly IMenuRoleApplication _menuRoleApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public MenuRolesController(IMenuRoleApplication menuRoleApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _menuRoleApplication = menuRoleApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListmenuRoles([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _menuRoleApplication.ListMenuRoles(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsMenuRoles();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectMenuRoles()
        {
            var response = await _menuRoleApplication.ListSelectMenuRoles();
            return Ok(response);
        }

        [HttpGet("{menuRolesId:int}")]
        public async Task<IActionResult> MenuRoleById(int menuRolesId)
        {
            var response = await _menuRoleApplication.MenuRoleById(menuRolesId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterMenuRole([FromBody] MenuRoleRequestDto requestDto)
        {
            var response = await _menuRoleApplication.RegisterMenuRole(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{menuRolesId:int}")]
        public async Task<IActionResult> EditMenuRole(int menuRolesId, [FromBody] MenuRoleRequestDto requestDto)
        {
            var response = await _menuRoleApplication.EditMenuRole(menuRolesId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{menuRolesId:int}")]
        public async Task<IActionResult> RemoveMenuRole(int menuRolesId)
        {
            var response = await _menuRoleApplication.RemoveMenuRole(menuRolesId);
            return Ok(response);
        }

        [HttpPut("Activate/{menuRolesId:int}")]
        public async Task<IActionResult> ActivateMenuRole(int menuRolesId)
        {
            var response = await _menuRoleApplication.RecoverDeletedMenuRole(menuRolesId);
            return Ok(response);
        }
    }
}
