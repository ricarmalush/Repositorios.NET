using FluentValidation;
using WebApiScheduleControl.Application.Dtos.SigningUp.Request;

namespace WebApiScheduleControl.Application.Validators
{
    public class SigningValidator : AbstractValidator<SigningUpRequestDto>
    {
        public SigningValidator()
        {
            RuleFor(x => x.UserId)
               .Must(id => id > 0).WithMessage("El campo usuario debe ser un número entero positivo");

            RuleFor(x => x.SigningDateTime)
                    .NotEmpty().WithMessage("La fecha y hora es obligatoria.")
                    .Must(date => date > DateTime.MinValue).WithMessage("La fecha y hora no es válida.");
        }
    }
}