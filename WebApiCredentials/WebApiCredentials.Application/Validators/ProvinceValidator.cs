using FluentValidation;
using WebApiCredentials.Application.Dtos.Province.Request;

namespace WebApiCredentials.Application.Validators
{
    public class ProvinceValidator : AbstractValidator<ProvinceRequestDto>
    {
        public ProvinceValidator()
        {
            RuleFor(x => x.CountryId)
                .NotNull().WithMessage("El campo CountryId país no puede ser nulo")
                .Must(id => id > 0).WithMessage("El campo CountryId país debe ser un número entero positivo");

            RuleFor(x => x.Name)
               .NotNull().WithMessage("El campo Provincia no puede ser nulo.")
               .NotEmpty().WithMessage("El campo Provincia no puede ser vacío.");
        }
    }
}
