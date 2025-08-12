using FluentValidation;
using WebApiCredentials.Application.Dtos.Department.Request;

namespace WebApiCredentials.Application.Validators
{
    public class DepartmentValidator : AbstractValidator<DepartmentRequestDto>
    {
        public DepartmentValidator()
        {
            RuleFor(x => x.Name)
                .NotNull().WithMessage("El campo Departamento no puede ser nulo.")
                .NotEmpty().WithMessage("El campo Departamento no puede ser vacío.");
        }
    }
}
