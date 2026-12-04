using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators;

public abstract class RegistroValidatorBase<T> : AbstractValidator<T>
    where T : RegistroDTO
{
    protected RegistroValidatorBase()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Matricula)
            .NotEmpty().WithMessage("La matrícula es obligatoria.")
            .Length(5, 20).WithMessage("La matrícula debe tener entre 5 y 20 caracteres.");

        RuleFor(x => x.CorreoInst)
            .NotEmpty().WithMessage("El correo institucional es obligatorio.")
            .EmailAddress().WithMessage("El correo institucional no es válido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula.")
            .Matches(@"[a-z]").WithMessage("La contraseña debe contener al menos una minúscula.")
            .Matches(@"\d").WithMessage("La contraseña debe contener al menos un número.");
    }
}