using FluentValidation;
using WebApiCredentials.Application.Dtos.MenuRole.Request;

namespace WebApiCredentials.Application.Validators
{
    public class MenuRoleValidator : AbstractValidator<MenuRoleRequestDto>
    {
        public MenuRoleValidator()
        {
            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("El campo Role Id no puede ser vacío.");

            RuleFor(x => x.MenuId)
                .NotEmpty().WithMessage("El campo Menu Id no puede ser vacío.");
        }
    }
}