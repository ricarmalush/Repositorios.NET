using FluentValidation;
using WebApiCredentials.Application.Dtos.User.Request;

namespace WebApiCredentials.Application.Validators
{
    public class UserValidator : AbstractValidator<UserRequestDto>
    {
        public UserValidator()
        {

            RuleFor(x => x.NumDocument)
               .NotNull().WithMessage("El campo número de documento no puede ser nulo.")
               .NotEmpty().WithMessage("El campo número de documento no puede ser vacío.");

            RuleFor(x => x.Name)
               .NotNull().WithMessage("El campo nombre no puede ser nulo.")
               .NotEmpty().WithMessage("El campo nombre no puede ser vacío.");

            RuleFor(x => x.LastName1)
              .NotNull().WithMessage("El campo apellido 1 no puede ser nulo.")
              .NotEmpty().WithMessage("El campo apellido 1 no puede ser vacío.");

            RuleFor(x => x.UserName)
              .NotNull().WithMessage("El campo UserName no puede ser nulo.")
              .NotEmpty().WithMessage("El campo UserName no puede ser vacío.");

            RuleFor(x => x.Password)
              .NotNull().WithMessage("El campo Password no puede ser nulo.")
              .NotEmpty().WithMessage("El campo Password no puede ser vacío.");


        }
    }
}
