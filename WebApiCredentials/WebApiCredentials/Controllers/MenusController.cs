using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Menu.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MenusController : ControllerBase
    {
        private readonly IMenuApplication _menuApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public MenusController(IMenuApplication menuApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _menuApplication = menuApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListMenus([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _menuApplication.ListMenus(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsMenu();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectMenus()
        {
            var response = await _menuApplication.ListSelectMenus();
            return Ok(response);
        }

        [HttpGet("{menuId:int}")]
        public async Task<IActionResult> MenuById(int menuId)
        {
            var response = await _menuApplication.MenuById(menuId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterMenu([FromBody] MenuRequestDto requestDto)
        {
            var response = await _menuApplication.RegisterMenu(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{menuId:int}")]
        public async Task<IActionResult> EditMenu(int menuId, [FromBody] MenuRequestDto requestDto)
        {
            var response = await _menuApplication.EditMenu(menuId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{menuId:int}")]
        public async Task<IActionResult> RemoveMenu(int menuId)
        {
            var response = await _menuApplication.RemoveMenu(menuId);
            return Ok(response);
        }

        [HttpPut("Activate/{menuId:int}")]
        public async Task<IActionResult> ActivateMenu(int menuId)
        {
            var response = await _menuApplication.RecoverDeletedMenu(menuId);
            return Ok(response);
        }
    }
}


