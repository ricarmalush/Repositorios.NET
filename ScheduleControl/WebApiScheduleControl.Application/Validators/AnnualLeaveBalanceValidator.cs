using FluentValidation;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Request;

namespace WebApiScheduleControl.Application.Validators
{
    public class AnnualLeaveBalanceValidator : AbstractValidator<AnnualLeaveBalanceRequestDto>
    {
        public AnnualLeaveBalanceValidator()
        {
            RuleFor(x => x.UserId)
                .Must(id => id > 0).WithMessage("El campo usuario debe ser un número entero positivo");

            RuleFor(x => x.Anyo)
                .NotNull().WithMessage("El campo año no puede ser vacío")
                .NotEmpty().WithMessage("El campo año no puede ser vacío.");


            RuleFor(x => x.DaysAvailable)
                .NotNull().WithMessage("El campo día no puede ser vacío")
                .NotEmpty().WithMessage("El campo dóa no puede ser vacío.");
        }
        
    }
}
