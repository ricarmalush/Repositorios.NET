using FluentValidation;
using WebApiCredentials.Application.Dtos.Menu.Request;

namespace WebApiCredentials.Application.Validators
{
    public class MenuValidator : AbstractValidator<MenuRequestDto>
    {
        public MenuValidator()
        {
            RuleFor(x => x.Name)
                .NotNull().WithMessage("El campo menú no puede ser nulo.")
                .NotEmpty().WithMessage("El campo menú no puede ser vacío.");

        }
    }
}
