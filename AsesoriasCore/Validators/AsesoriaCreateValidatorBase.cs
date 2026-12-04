using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators;

public abstract class AsesoriaCreateValidatorBase<T> : AbstractValidator<T>
    where T : AsesoriaCreateDTO
{
    protected AsesoriaCreateValidatorBase()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.MateriaId)
            .GreaterThan(0).WithMessage("Debes seleccionar una materia del catálogo.");

        RuleFor(x => x.FechaHoraInicio)
            .Must(fecha => fecha != default && fecha > DateTime.Now)
            .WithMessage("La fecha y hora de inicio deben ser posteriores a la fecha actual.");

        RuleFor(x => x.FechaHoraFin)
            .Must(fecha => fecha != default)
            .WithMessage("La fecha y hora de fin no son válidas.")
            .Must((dto, fin) => fin > dto.FechaHoraInicio)
            .WithMessage("La fecha y hora de fin deben ser posteriores a las de inicio.");

        RuleFor(x => x.Lugar)
            .NotEmpty().WithMessage("El lugar es obligatorio.")
            .MaximumLength(150).WithMessage("El lugar no puede superar los 150 caracteres.");

        RuleFor(x => x.CupoMax)
            .InclusiveBetween(1, 50)
            .WithMessage("El cupo debe estar entre 1 y 50 alumnos.");

        RuleFor(x => x.Descripcion)
            .MaximumLength(500).WithMessage("La descripción no puede superar los 500 caracteres.");
    }
}