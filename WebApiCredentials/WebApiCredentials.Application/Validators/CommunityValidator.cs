using FluentValidation;
using WebApiCredentials.Application.Dtos.Community.Request;

namespace WebApiCredentials.Application.Validators
{
    public class CommunityValidator : AbstractValidator<CommunityRequestDto>
    {
        public CommunityValidator()
        {
            RuleFor(x => x.ProvinceId)
                .NotNull().WithMessage("El campo ProvinceId país no puede ser nulo")
                .Must(id => id > 0).WithMessage("El campo ProvinceId país debe ser un número entero positivo");

            RuleFor(x => x.Name)
               .NotNull().WithMessage("El campo Comunidad no puede ser nulo.")
               .NotEmpty().WithMessage("El campo Comunidad no puede ser vacío.");

            RuleFor(x => x.CP)
               .NotNull().WithMessage("El campo CP no puede ser nulo.")
               .NotEmpty().WithMessage("El campo CP no puede ser vacío.");
        }
    }
}
