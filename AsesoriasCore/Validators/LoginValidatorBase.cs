using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators;

public abstract class LoginValidatorBase<T> : AbstractValidator<T>
    where T : LoginDTO
{
    protected LoginValidatorBase()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.CorreoInst)
            .NotEmpty().WithMessage("El correo institucional es obligatorio.")
            .EmailAddress().WithMessage("El correo institucional no es válido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}
