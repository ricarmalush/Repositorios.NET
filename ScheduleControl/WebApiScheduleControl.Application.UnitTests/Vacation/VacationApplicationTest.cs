using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using WebApiScheduleControl.Application.Dtos.Vacation.Request;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.CrossCutting;

namespace WebApiScheduleControl.Application.UnitTests.Vacation
{
    [TestClass]
    public class VacationApplicationTest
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
        public async Task RegisterVacation_WhenSendingNullValuesOrEmpty_ValidationErrors()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IVacationApplication>();

            //Arrange
            var userId = 0;
            var state = 0;
            var status = "";
            var expected = ApplicationMessage.MESSAGE_VALIDATE;

            //Act
            var result = await context!.RegisterVacation(new VacationRequestDto()
            {
                UserId = userId,
                State = state,
                Status = status
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }
    }
}
