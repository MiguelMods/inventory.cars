// @ClaudeCode: touch here - LoginRequest validation
using FluentValidation;
using inventory.cars.api.Model.Request;

namespace inventory.cars.api.Model.Validator
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("El usuario es obligatorio.")
                .MaximumLength(100);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MaximumLength(200);
        }
    }
}
