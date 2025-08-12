using FluentValidation;
using WebApiCredentials.Application.Dtos.Company.Request;

namespace WebApiCredentials.Application.Validators
{
    public class CompanyValidator : AbstractValidator<CompanyRequestDto>
    {
        public CompanyValidator()
        {
            RuleFor(x => x.DocumentTypeId)
                .NotNull().WithMessage("El campo Tipo de documento no puede ser nulo")
                .Must(id => id > 0).WithMessage("El campo Tipo de documento debe ser un número entero positivo");

            RuleFor(x => x.CommunityId)
               .NotNull().WithMessage("El campo comunidad no puede ser nulo")
               .Must(id => id > 0).WithMessage("El campo comunidad debe ser un número entero positivo");

            RuleFor(x => x.Name)
               .NotNull().WithMessage("El campo compañia no puede ser nulo.")
               .NotEmpty().WithMessage("El campo compañía no puede ser vacío.");

            RuleFor(x => x.NumDocument)
               .NotNull().WithMessage("El campo número de documento no puede ser nulo.")
               .NotEmpty().WithMessage("El campo número de documento no puede ser vacío.");
        }
    }
}