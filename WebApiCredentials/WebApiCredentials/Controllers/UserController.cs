using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Dtos.User.Request;
using WebApiCredentials.Application.Dtos.User.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserApplication _userApplication;
        private readonly IGenerateExcelApplication _generateExcelApplication;
        private readonly ApiCredentialsContext _context;
        private readonly IMapper _mapper;

        public UserController(IUserApplication userApplication, IGenerateExcelApplication generateExcelApplication, ApiCredentialsContext context, IMapper mapper)
        {
            _userApplication = userApplication;
            _generateExcelApplication = generateExcelApplication;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> ListUsers([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _userApplication.ListUsers(filters);

            if ((bool)filters.Download!)
            {
                var columnNames = ExcelColumnNames.GetColumnsUsers();
                var fileBytes = _generateExcelApplication.GenerateToExcel(response.Data!, columnNames);
                return File(fileBytes, ContentType.ContentTypeExcel);
            }

            return Ok(response);
        }

        [HttpGet("Select")]
        public async Task<IActionResult> ListSelectUsers()
        {
            var response = await _userApplication.ListSelectUsers();
            return Ok(response);
        }

        [HttpGet("{userNumDocument}")]
        public async Task<IActionResult> UserByNumDocuemnt(string userNumDocument)
        {
            var result = await _context.Users.Where(x => x.NumDocument == userNumDocument).ToListAsync();
            var response = _mapper.Map<IEnumerable<UserResponseDto>>(result);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> RegisterUser([FromBody] UserRequestDto requestDto)
        {
            var response = await _userApplication.RegisterUser(requestDto);
            return Ok(response);
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> UserById(int userId)
        {
            var response = await _userApplication.UserById(userId);
            return Ok(response);
        }

        [HttpPut("Edit/{userId:int}")]
        public async Task<IActionResult> EditUser(int userId, [FromBody] UserRequestDto requestDto)
        {
            var response = await _userApplication.EditUser(userId, requestDto);
            return Ok(response);
        }

        [HttpPut("Remove/{userId:int}")]
        public async Task<IActionResult> RemoveUser(int userId)
        {
            var response = await _userApplication.RemoveUser(userId);
            return Ok(response);
        }

        [HttpPut("Activate/{userId:int}")]
        public async Task<IActionResult> ActivateRole(int userId)
        {
            var response = await _userApplication.RecoverDeletedUser(userId);
            return Ok(response);
        }
    }
}