using FluentValidation;
using WebApiCredentials.Application.Dtos.Roles.Request;

namespace WebApiCredentials.Application.Validators
{
    public class RoleValidator : AbstractValidator<RoleRequestDto>
    {
        public RoleValidator()
        {
            RuleFor(x => x.Name)
                .NotNull().WithMessage("El campo Rol no puede ser nulo.")
                .NotEmpty().WithMessage("El campo Role no puede ser vacío.");
        }
    }
}