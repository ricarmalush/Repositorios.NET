using FluentValidation;
using WebApiCredentials.Application.Dtos.DocumentType.Request;

namespace WebApiCredentials.Application.Validators
{
    public class DocumentTypeValidator : AbstractValidator<DocumentTypeRequestDto>
    {
        public DocumentTypeValidator()
        {
            RuleFor(x => x.Name)
                .NotNull().WithMessage("El campo tipo de documento no puede ser nulo.")
                .NotEmpty().WithMessage("El campo tipo de documento no puede ser vacío.");
        }
    }
}