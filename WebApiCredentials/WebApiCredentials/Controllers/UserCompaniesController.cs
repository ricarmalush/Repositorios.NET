using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.UserCompany.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Services;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserCompaniesController : ControllerBase
    {
        private readonly IUserCompanyApplication _userCompanyApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public UserCompaniesController(IUserCompanyApplication userCompanyApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _userCompanyApplication = userCompanyApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListUserCompanies([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _userCompanyApplication.ListUserCompanies(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsUsers();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterUserCompany([FromBody] UserCompanyRequestDto requestDto)
        {
            var response = await _userCompanyApplication.RegisterUserCompany(requestDto);
            return Ok(response);
        }

        [HttpGet("{userCompanyId:int}")]
        public async Task<IActionResult> UserCompanyById(int userCompanyId)
        {
            var response = await _userCompanyApplication.UserCompanyById(userCompanyId);
            return Ok(response);
        }

        [HttpPut("Edit/{userCompanyId:int}")]
        public async Task<IActionResult> EditUserCompany(int userCompanyId, [FromBody] UserCompanyRequestDto requestDto)
        {
            var response = await _userCompanyApplication.EditUserCompany(userCompanyId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{userCompanyId:int}")]
        public async Task<IActionResult> RemoveUserCompany(int userCompanyId)
        {
            var response = await _userCompanyApplication.RemoveUserCompany(userCompanyId);
            return Ok(response);
        }

        [HttpPut("Activate/{userCompanyId:int}")]
        public async Task<IActionResult> ActivateUserCompany(int userCompanyId)
        {
            var response = await _userCompanyApplication.RecoverDeletedUserCompany(userCompanyId);
            return Ok(response);
        }

    }
}
