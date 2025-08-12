using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using WebApiScheduleControl.Application.Dtos.Holiday.Request;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Infrastructure.Token;

namespace WebApiScheduleControl.Application.UnitTests.Holiday
{
    [TestClass]
    public class HolidayApplicationTest
    {
        private static WebApplicationFactory<Program>? _factory = null;
        private static IServiceScopeFactory? _scopeFactory = null;

        [ClassInitialize]
        public static void Initialize(TestContext context)
        {
            _factory = new CustomWebApplicationFactory();
            _scopeFactory = _factory.Services.GetService<IServiceScopeFactory>();
        }

        [TestMethod]
        public void GetAccessToken_Returns_Token_From_Authorization_Header()
        {
            // Arrange
            var expectedToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyIiwiZG5pIjoiWTA4MDk5MzNXIiwiZW1haWwiOiJyaWNhcm1hbHVzaEBnbWFpbC5jb20iLCJmYW1pbHlfbmFtZSI6InJydWl6IiwianRpIjoiMWRlYTk2NzgtMDkxYS00MDI1LTkwM2UtMDRjYjdhZGVlYWRhIiwiaWF0IjoiYmY4NzU4YWYtZWM0Mi00YjUyLWE2MTgtNGFhMjEyNjJkNzAzIiwibmJmIjoxNzE1OTY4NjE2LCJleHAiOjE3MTU5NzIyMTYsImlzcyI6Imh0dHBzOi8vc2lydGVjaC5jb20ucGUvIiwiYXVkIjoiaHR0cHM6Ly9zaXJ0ZWNoLmNvbS5wZS8ifQ.36xmI8nQ4r7mukBIO8qHj455NWAwIwufL9DehEjRbL4";

            // Mock del IHttpContextAccessor
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            // Configuración del contexto HTTP simulado
            var httpContextMock = new Mock<HttpContext>();
            var httpRequestMock = new Mock<HttpRequest>();
            var headers = new HeaderDictionary { { "Authorization", "Bearer " + expectedToken } };
            httpRequestMock.SetupGet(r => r.Headers).Returns(headers);
            httpContextMock.SetupGet(c => c.Request).Returns(httpRequestMock.Object);
            httpContextAccessorMock.SetupGet(a => a.HttpContext).Returns(httpContextMock.Object);

            // Creación del servicio con el IHttpContextAccessor mockeado
            var tokenService = new TokenService(httpContextAccessorMock.Object);

            // Act
            var accessToken = tokenService.GetAccessToken();

            // Assert
            Assert.AreEqual(expectedToken, accessToken);
        }

        [TestMethod]
        public async Task RegisterCountry_WhenSendingNullValuesOrEmpty_ValidationErrors()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            //Arrange
            var HolidayName = "";
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_VALIDATE;

            //Act
            var result = await context!.RegisterHoliday(new HolidayRequestDto()
            {
                HolidayName = HolidayName,
                State = state
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RegisterHoliday_WhenSendingCorrectValues_RegisteredSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            // Arrange
            var holidayName = "Año Nuevo";
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_SAVE;

            // Llamar al método RegisterCountry
            var result = await context!.RegisterHoliday(new HolidayRequestDto()
            {
                HolidayName = holidayName,
                State = state
            });

            // Assert
            // Comparar el mensaje esperado con el mensaje actual
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public async Task RegisterHoliday_WhenSendingCorrectValues_RegisterDuplicated()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            // Arrange
            var holidayName = "Año Nuevo";
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_EXISTS;

            // Llamar al método RegisterCountry
            var result = await context!.RegisterHoliday(new HolidayRequestDto()
            {
                HolidayName = holidayName,
                State = state
            });

            // Assert
            // Comparar el mensaje esperado con el mensaje actual
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public async Task EditHoliday_WhenFoundRegister_EditSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            //Arrange
            var holidayName = "Año Nuevo";
            var state = 1;
            var holidayId = 1;
            var expected = ApplicationMessage.MESSAGE_UPDATE;

            //Act
            var result = await context!.EditHoliday(holidayId, new HolidayRequestDto()
            {
                HolidayName = holidayName,
                State = state
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task NoEditHoliday_WhenFoundRegisterDuplicated_NoEdit()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            //Arrange
            var holidayId = 2;

            HolidayRequestDto holidayRequestDto = new()
            {
                HolidayName = "Año Nuevo",
                State = 1
            };

            var expected = ApplicationMessage.MESSAGE_UPDATE_REPEAT;

            //Act
            var result = await context!.EditHoliday(holidayId, holidayRequestDto);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RemoveHoliday_WhenNotFoundRegisterToRemove_MessageQueryValueNull()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            //Arrange
            int holidayId = 0;
            var expected = ApplicationMessage.MESSAGE_VALUE_NULL;

            //Act
            var result = await context!.RemoveHoliday(holidayId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RemoveHoliday_WhenFoundRegister_ReomvedSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            //Arrange
            var holidayId = 2;
            var expected = ApplicationMessage.MESSAGE_DELETE;
            //Act
            var result = await context!.RemoveHoliday(holidayId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task ActivateHoliday_WhenFoundRegister_RecoverDeletedSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IHolidayApplication>();

            //Arrange
            var holidayId = 2;
            var expected = ApplicationMessage.MESSAGE_ACTIVATE;

            //Act
            var result = await context!.RecoverDeletedHoliday(holidayId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }
    }
}
