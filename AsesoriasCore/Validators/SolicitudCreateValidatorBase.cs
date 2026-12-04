using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators;

public abstract class SolicitudCreateValidatorBase<T> : AbstractValidator<T>
    where T : SolicitudCreateDTO
{
    protected SolicitudCreateValidatorBase()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.AsesoriaId)
            .GreaterThan(0).WithMessage("Debes indicar la asesoría a la que quieres inscribirte.");
    }
}