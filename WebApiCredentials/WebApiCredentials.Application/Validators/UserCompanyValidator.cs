using FluentValidation;
using WebApiCredentials.Application.Dtos.UserCompany.Request;

namespace WebApiCredentials.Application.Validators
{
    public class UserCompanyValidator : AbstractValidator<UserCompanyRequestDto>
    {
        public UserCompanyValidator()
        {
            RuleFor(x => x.UserId)
               .NotNull().WithMessage("El campo User Id no puede ser nulo")
               .Must(id => id > 0).WithMessage("El campo User Id debe ser un número entero positivo");

            RuleFor(x => x.CompanyId)
               .NotNull().WithMessage("El campo Company Id no puede ser nulo")
               .Must(id => id > 0).WithMessage("El campo Company Id debe ser un número entero positivo");


            RuleFor(x => x.DepartmentId)
               .NotNull().WithMessage("El campo department Id no puede ser nulo")
               .Must(id => id > 0).WithMessage("El campo department Id debe ser un número entero positivo");

        }
    }
}
