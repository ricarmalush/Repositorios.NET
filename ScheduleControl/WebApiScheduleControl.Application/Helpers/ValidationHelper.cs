using FluentValidation;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.CrossCutting;

namespace WebApiScheduleControl.Application.Helpers
{
    public static class ValidationHelper
    {
        public static async Task<BaseResponse<bool>> HandleValidationResult<T>(IValidator<T> validator, T requestDto)
        {
            var validationResult = await validator.ValidateAsync(requestDto);

            if (!validationResult.IsValid)
            {
                return new BaseResponse<bool>
                {
                    IsSuccess = false,
                    Message = ApplicationMessage.MESSAGE_VALIDATE,
                    Errors = validationResult.Errors
                };
            }

            return new BaseResponse<bool> { IsSuccess = true };
        }

        public static BaseResponse<T> CreateValidationResponse<T>(bool isValid, string message, int record)
        {
            if (!isValid && record == 4)
            {
                WatchLogger.Log(message);
                return new BaseResponse<T>
                {
                    IsSuccess = isValid,
                    Message = message,
                };
            }

            return new BaseResponse<T> { IsSuccess = true };
        }

        
    }

}
