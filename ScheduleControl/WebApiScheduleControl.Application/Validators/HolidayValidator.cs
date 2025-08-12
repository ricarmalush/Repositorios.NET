using FluentValidation;
using WebApiScheduleControl.Application.Dtos.Holiday.Request;

namespace WebApiScheduleControl.Application.Validators
{
    public class HolidayValidator : AbstractValidator<HolidayRequestDto>
    {
        public HolidayValidator()
        {
            RuleFor(x => x.HolidayName)
                .NotNull().WithMessage("El campo dia festivo no puede ser nulo.")
                .NotEmpty().WithMessage("El campo día festivo no puede ser vacío.");
        }
    }
}