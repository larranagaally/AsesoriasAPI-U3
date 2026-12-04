using AsesoriasAPI.Entities;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Mappers;

public static class SolicitudMapper
{
    public static SolicitudDTO ToDTO(this Solicitud entity)
    {
        return new SolicitudDTO
        {
            Id = entity.Id,
            AsesoriaId = entity.AsesoriaId,
            MateriaNombre = entity.Asesoria?.Materia?.Nombre ?? string.Empty,
            FechaHoraInicio = entity.Asesoria?.FechaHoraInicio ?? default,
            FechaHoraFin = entity.Asesoria?.FechaHoraFin ?? default,
            Lugar = entity.Asesoria?.Lugar ?? string.Empty,
            AlumnoSoliId = entity.AlumnoSoli,
            AlumnoSoliNombre = entity.AlumnoSoliNavigation?.Nombre ?? string.Empty,
            Estado = entity.Estado,
            FechaSolicitud = entity.FechaSolicitud
        };
    }

    public static Solicitud ToEntity(this SolicitudCreateDTO dto, int alumnoId)
    {
        return new Solicitud
        {
            AsesoriaId = dto.AsesoriaId,
            AlumnoSoli = alumnoId,
            FechaSolicitud = DateTime.UtcNow,
            Estado = "Pendiente"
        };
    }
}