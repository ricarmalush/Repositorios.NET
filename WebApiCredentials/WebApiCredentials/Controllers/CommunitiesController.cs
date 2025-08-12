using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.Community.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Services;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CommunitiesController : ControllerBase
    {
        private readonly ICommunityApplication _communityApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public CommunitiesController(ICommunityApplication communityApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _communityApplication = communityApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListCommunities([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _communityApplication.ListCommunities(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsCommunities();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectCommunities()
        {
            var response = await _communityApplication.ListSelectCommunities();
            return Ok(response);
        }

        [HttpGet("{communityId:int}")]
        public async Task<IActionResult> CommunityById(int communityId)
        {
            var response = await _communityApplication.CommunityById(communityId);
            return Ok(response);
        }

        [HttpGet("CommunityByProvince/{provinceId}")]
        public async Task<IActionResult> CommunityByProvince(int provinceId)
        {
            var response = await _communityApplication.CommunityByProvince(provinceId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterCommunity([FromBody] CommunityRequestDto requestDto)
        {
            var response = await _communityApplication.RegisterCommunity(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{communityId:int}")]
        public async Task<IActionResult> EditCountry(int communityId, [FromBody] CommunityRequestDto requestDto)
        {
            var response = await _communityApplication.EditCommunity(communityId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{communityId:int}")]
        public async Task<IActionResult> RemoveCountry(int communityId)
        {
            var response = await _communityApplication.RemoveCommunity(communityId);
            return Ok(response);
        }

        [HttpPut("Activate/{communityId:int}")]
        public async Task<IActionResult> ActivateProvince(int communityId)
        {
            var response = await _communityApplication.RecoverDeletedCommunity(communityId);
            return Ok(response);
        }



    }
}
