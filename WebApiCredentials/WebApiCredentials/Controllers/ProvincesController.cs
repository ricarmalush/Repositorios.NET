using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Province.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProvincesController : ControllerBase
    {
        private readonly IProvinceApplication _provinceApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public ProvincesController(IProvinceApplication provinceApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _provinceApplication = provinceApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListProvinces([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _provinceApplication.ListProvinces(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsProvinces();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("ProvinceByCountry/{countryId}")]
        public async Task<IActionResult> ProvinceByCountry(int countryId)
        {
            var response = await _provinceApplication.ProvinceByCountry(countryId);
            return Ok(response);
        }

        [HttpGet("{provinceId:int}")]
        public async Task<IActionResult> ProvinceById(int provinceId)
        {
            var response = await _provinceApplication.ProvinceById(provinceId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterProvince([FromBody] ProvinceRequestDto requestDto)
        {
            var response = await _provinceApplication.RegisterProvince(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{provinceId:int}")]
        public async Task<IActionResult> EditCountry(int provinceId, [FromBody] ProvinceRequestDto requestDto)
        {
            var response = await _provinceApplication.EditProvince(provinceId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{provinceId:int}")]
        public async Task<IActionResult> RemoveCountry(int provinceId)
        {
            var response = await _provinceApplication.RemoveProvince(provinceId);
            return Ok(response);
        }

        [HttpPut("RecoverDeletedProvince/{provinceId:int}")]
        public async Task<IActionResult> RecoverDeletedProvince(int provinceId)
        {
            var response = await _provinceApplication.RecoverDeletedProvince(provinceId);
            return Ok(response);
        }
    }
}


