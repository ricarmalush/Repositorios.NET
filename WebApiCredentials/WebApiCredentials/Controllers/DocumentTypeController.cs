using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.DocumentType.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTypeController : ControllerBase
    {
        private readonly IDocumentTypeApplication _documentTypeApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;

        public DocumentTypeController(IDocumentTypeApplication documentTypeApplication, IGenerateExcelApplication generateExcelApplication)
        {
            _documentTypeApplication = documentTypeApplication;
            _generateExcelApplication = generateExcelApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListDocumentTypes([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _documentTypeApplication.ListDocumentTypes(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsDocumentType();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectDocumentType()
        {
            var response = await _documentTypeApplication.ListSelectDocumentTypes();
            return Ok(response);
        }

        [HttpGet("{documentTypeId:int}")]
        public async Task<IActionResult> CountryById(int documentTypeId)
        {
            var response = await _documentTypeApplication.DocumentTypeById(documentTypeId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterDocumentType([FromBody] DocumentTypeRequestDto requestDto)
        {
            var response = await _documentTypeApplication.RegisterDocumentType(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{documentTypeId:int}")]
        public async Task<IActionResult> EditCountry(int documentTypeId, [FromBody] DocumentTypeRequestDto requestDto)
        {
            var response = await _documentTypeApplication.EditDocumentType(documentTypeId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{documentTypeId:int}")]
        public async Task<IActionResult> RemoveDocumentType(int documentTypeId)
        {
            var response = await _documentTypeApplication.RemoveDocumentType(documentTypeId);
            return Ok(response);
        }

        [HttpPut("RecoverDeleteDocumentype/{documentTypeId:int}")]
        public async Task<IActionResult> RecoverDeleteDocumentype(int documentTypeId)
        {
            var response = await _documentTypeApplication.RecoverDeletedDocumentType(documentTypeId);
            return Ok(response);
        }
    }
}


