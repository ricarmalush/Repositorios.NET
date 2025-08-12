using FluentValidation;
using WebApiScheduleControl.Application.Dtos.CompanyHour.Request;

namespace WebApiScheduleControl.Application.Validators
{
    public class CompanyHourValidator : AbstractValidator<CompanyHourRequestDto>
    {
        public CompanyHourValidator()
        {
            RuleFor(x => x.UserId)
                .Must(id => id > 0).WithMessage("El campo usuario debe ser un número entero positivo");



        }
    }
}
