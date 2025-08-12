using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Country.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryApplication _countryApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public CountriesController(ICountryApplication countryApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _countryApplication = countryApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListCountries([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _countryApplication.ListCountries(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsCountries();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectCountries()
        {
            var response = await _countryApplication.ListSelectCountries();
            return Ok(response);
        }

        [HttpGet("{countryId:int}")]
        public async Task<IActionResult> CountryById(int countryId)
        {
            var response = await _countryApplication.CountryById(countryId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterCountry([FromBody] CountryRequestDto requestDto)
        {
            var response = await _countryApplication.RegisterCountry(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{countryId:int}")]
        public async Task<IActionResult> EditCountry(int countryId, [FromBody] CountryRequestDto requestDto)
        {
            var response = await _countryApplication.EditCountry(countryId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{countryId:int}")]
        public async Task<IActionResult> RemoveCountry(int countryId)
        {
            var response = await _countryApplication.RemoveCountry(countryId);
            return Ok(response);
        }

        [HttpPut("RecoverDeleteCountry/{countryId:int}")]
        public async Task<IActionResult> RecoverDeleteCountry(int countryId)
        {
            var response = await _countryApplication.RecoverDeletedCountry(countryId);
            return Ok(response);
        }
    }
}

