using FluentValidation;
using WebApiCredentials.Application.Dtos.Country.Request;

namespace WebApiCredentials.Application.Validators
{
    public class CountryValidator : AbstractValidator<CountryRequestDto>
    {
        public CountryValidator()
        {
            RuleFor(x => x.Name)
                .NotNull().WithMessage("El campo País no puede ser nulo.")
                .NotEmpty().WithMessage("El campo País no puede ser vacío.");
        }
    }
}