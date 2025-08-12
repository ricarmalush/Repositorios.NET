using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Request;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.CrossCutting;

namespace WebApiScheduleControl.Application.UnitTests.AnnualLeaveBalance
{
    [TestClass]
    public class AnnualLeaveBalanceApplicationTest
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
        public async Task RegisterAnnualLeave_WhenSendingNullValuesOrEmpty_ValidationErrors()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            //Arrange
            var userId = 0;
            var state = 0;
            var expected = ApplicationMessage.MESSAGE_VALIDATE;

            //Act
            var result = await context!.RegisterAnnualLeaveBalances(new AnnualLeaveBalanceRequestDto()
            {
                UserId = userId,
                State = state
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RegisterAnnualLeaveBalance_WhenSendingCorrectValues_RegisteredSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            // Arrange
            var userId = 1;
            var anyo = 2024;
            var daysAvailable = 22;
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_SAVE;

            var result = await context!.RegisterAnnualLeaveBalances(new AnnualLeaveBalanceRequestDto()
            {
                UserId = userId,
                Anyo = anyo,
                DaysAvailable = daysAvailable,
                State = state
            });

            // Assert
            // Comparar el mensaje esperado con el mensaje actual
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public async Task RegisterAnnualLeaveBalance_WhenSendingCorrectValues_RegisterDuplicated()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            // Arrange
            var userId = 1;
            var anyo = 2024;
            var daysAvailable = 22;
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_EXISTS;

            var result = await context!.RegisterAnnualLeaveBalances(new AnnualLeaveBalanceRequestDto()
            {
                UserId = userId,
                Anyo = anyo,
                DaysAvailable = daysAvailable,
                State = state
            });

            // Assert
            // Comparar el mensaje esperado con el mensaje actual
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public async Task EditAnnualLeaveBalance_WhenFoundRegister_EditSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            //Arrange
            var annualLeaveBalanceId = 1;
            var userId = 1;
            var anyo = 2024;
            var daysAvailable = 22;
            var state = 1;
            var expected = ApplicationMessage.MESSAGE_UPDATE;

            //Act
            var result = await context!.EditAnnualLeaveBalances(annualLeaveBalanceId, new AnnualLeaveBalanceRequestDto()
            {
                UserId = userId,
                Anyo = anyo,
                DaysAvailable = daysAvailable,
                State = state
            });
            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task NoEditAnnualLeaveBalance_WhenFoundRegisterDuplicated_NoEdit()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            //Arrange
            var annualLeaveBalanceId = 2;

            AnnualLeaveBalanceRequestDto annualLeaveBalanceRequestDto = new()
            {
                UserId = 1,
                Anyo = 2024,
                DaysAvailable = 22,
                State = 1
            };

            var expected = ApplicationMessage.MESSAGE_UPDATE_REPEAT;

            //Act
            var result = await context!.EditAnnualLeaveBalances(annualLeaveBalanceId, annualLeaveBalanceRequestDto);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task RemoveAnnualLeaveBalance_WhenNotFoundRegisterToRemove_MessageQueryValueNull()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            //Arrange
            int annualLeaveBalanceId = 0;
            var expected = ApplicationMessage.MESSAGE_VALUE_NULL;

            //Act
            var result = await context!.RemoveAnnualLeaveBalances(annualLeaveBalanceId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task AnnualLeaveBalance_WhenFoundRegister_ReomvedSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            //Arrange
            var annualLeaveBalanceId = 1;
            var expected = ApplicationMessage.MESSAGE_DELETE;
            //Act
            var result = await context!.RemoveAnnualLeaveBalances(annualLeaveBalanceId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }

        [TestMethod]
        public async Task AnnualLeaveBalance_WhenFoundRegister_RecoverDeletedSuccessfully()
        {
            using var scope = _scopeFactory?.CreateScope();
            var context = scope?.ServiceProvider.GetService<IAnnualLeaveBalanceApplication>();

            //Arrange
            var annualLeaveBalanceId = 1;
            var expected = ApplicationMessage.MESSAGE_ACTIVATE;

            //Act
            var result = await context!.RecoverDeletedAnnualLeaveBalances(annualLeaveBalanceId);

            var current = result.Message;

            //Assert
            Assert.AreEqual(expected, current);
        }
    }
}
