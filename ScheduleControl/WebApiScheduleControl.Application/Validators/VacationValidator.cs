using FluentValidation;
using WebApiScheduleControl.Application.Dtos.Vacation.Request;

namespace WebApiScheduleControl.Application.Validators
{
    public class VacationValidator : AbstractValidator<VacationRequestDto>
    {
        public VacationValidator()
        {
            RuleFor(x => x.UserId)
                .Must(id => id > 0).WithMessage("El campo usuario debe ser un número entero positivo");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("El campo estado no puede ser nulo.")
                .NotEmpty().WithMessage("El campo estado no puede ser vacío.");
        }
    }
}
