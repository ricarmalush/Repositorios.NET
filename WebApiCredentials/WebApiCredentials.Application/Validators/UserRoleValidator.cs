using FluentValidation;
using WebApiCredentials.Application.Dtos.UserRole.Request;

namespace WebApiCredentials.Application.Validators
{
    public class UserRoleValidator : AbstractValidator<UserRoleRequestDto>
    {
        public UserRoleValidator()
        {
            RuleFor(x => x.RoleId)
               .NotNull().WithMessage("El campo Id Role no puede ser nulo.")
               .Must(id => id > 0).WithMessage("El campo Id Role debe ser un número entero positivo");

            RuleFor(x => x.UserId)
               .NotNull().WithMessage("El campo Id Usuario no puede ser nulo.")
               .Must(id => id > 0).WithMessage("El campo Id Usuario debe ser un número entero positivo");
        }
    }
}
