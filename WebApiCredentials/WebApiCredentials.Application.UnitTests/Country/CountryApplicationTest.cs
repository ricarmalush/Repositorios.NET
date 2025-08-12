using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using WebApiCredentials.Application.Dtos.Country.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Infrastructure.Token;

namespace WebApiCredentials.Application.UnitTests.Country
{
    [TestClass]
    public class CountryApplicationTest
    {
        private static WebApplicationFactory<Program>? _factory = null;
        private static IServiceScopeFactory? _scopeFactory = null;


        [ClassInitialize]
        public static void Initialize(TestContext _testContext)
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
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            //Arrange
            var name = "";
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_VALIDATE;

            //Act
            var result = await context!.RegisterCountry(new CountryRequestDto()
            {
                Name = name,
                State = state
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RegisterCountry_WhenSendingCorrectValues_RegisteredSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            // Arrange
            var name = "Francia";
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_SAVE;

            // Llamar al método RegisterCountry
            var result = await context!.RegisterCountry(new CountryRequestDto()
            {
                Name = name,
                State = state
            });

            // Assert
            // Comparar el mensaje esperado con el mensaje actual
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public async Task RegisterCountry_WhenSendingCorrectValues_RegisterDuplicated()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            // Arrange
            var name = "España";
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_EXISTS;

            // Llamar al método RegisterCountry
            var result = await context!.RegisterCountry(new CountryRequestDto()
            {
                Name = name,
                State = state
            });

            // Assert
            // Comparar el mensaje esperado con el mensaje actual
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public async Task EditCountry_WhenFoundRegister_EditSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            //Arrange
            var name = "España";
            var state = 1;
            var countryId = 1;
            var expected = ApplicationMessage.MESSAGE_UPDATE;

            //Act
            var result = await context!.EditCountry(countryId, new CountryRequestDto()
            {
                Name = name,
                State = state
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task NoEditCountry_WhenFoundRegisterDuplicated_NoEdit()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            //Arrange
            var countryId = 2;

            CountryRequestDto countryRequestDto = new CountryRequestDto
            {
                Name = "España",
                State = 1
            };

            var expected = ApplicationMessage.MESSAGE_UPDATE_REPEAT;

            //Act
            var result = await context!.EditCountry(countryId, countryRequestDto);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RemoveCountry_WhenNotFoundRegisterToRemove_MessageQueryValueNull()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            //Arrange
            int countryId = 0;
            var expected = ApplicationMessage.MESSAGE_VALUE_NULL;

            //Act
            var result = await context!.RemoveCountry(countryId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RemoveCountry_WhenFoundRegister_ReomvedSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            //Arrange
            var countryId = 2;
            var expected = ApplicationMessage.MESSAGE_DELETE;
            //Act
            var result = await context!.RemoveCountry(countryId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task ActivateCountry_WhenFoundRegister_RecoverDeletedSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<ICountryApplication>();

            //Arrange
            var countryId = 2;
            var expected = ApplicationMessage.MESSAGE_ACTIVATE;

            //Act
            var result = await context!.RecoverDeletedCountry(countryId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

    }
}
