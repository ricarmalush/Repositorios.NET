using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Community.Request;
using WebApiCredentials.Application.Dtos.Company.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Services;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyApplication _companyApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public CompaniesController(ICompanyApplication companyApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _companyApplication = companyApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListCCompany([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _companyApplication.ListCompanies(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsCompany();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterCompany([FromBody] CompanyRequestDto requestDto)
        {
            var response = await _companyApplication.RegisterCompany(requestDto);
            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectCompaniews()
        {
            var response = await _companyApplication.ListSelectCompanies();
            return Ok(response);
        }

        [HttpGet("{companyId:int}")]
        public async Task<IActionResult> CompanyById(int companyId)
        {
            var response = await _companyApplication.CompanyById(companyId);
            return Ok(response);
        }

        [HttpPut("Edit/{companyId:int}")]
        public async Task<IActionResult> EditCompany(int companyId, [FromBody] CompanyRequestDto requestDto)
        {
            var response = await _companyApplication.EditCompany(companyId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{companyId:int}")]
        public async Task<IActionResult> RemoveCompany(int companyId)
        {
            var response = await _companyApplication.RemoveCompany(companyId);
            return Ok(response);
        }

        [HttpPut("Activate/{companyId:int}")]
        public async Task<IActionResult> ActivateCompany(int companyId)
        {
            var response = await _companyApplication.RecoverDeletedCompany(companyId);
            return Ok(response);
        }

    }
}
