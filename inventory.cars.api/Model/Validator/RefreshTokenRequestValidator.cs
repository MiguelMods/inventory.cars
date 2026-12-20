// @ClaudeCode: touch here - RefreshTokenRequest validation
using FluentValidation;
using inventory.cars.api.Model.Request;

namespace inventory.cars.api.Model.Validator
{
    public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("El refresh token es obligatorio.")
                .MaximumLength(200);
        }
    }
}
