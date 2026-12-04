using AsesoriasAPI.Entities;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Mappers;

public static class AsesoriaMapper
{
    public static AsesoriaDTO ToDTO(this Asesoria entity)
    {
        var aceptadas = entity.Solicitud?.Count(s => s.Estado == "Aceptada") ?? 0;
        var pendientes = entity.Solicitud?.Count(s => s.Estado == "Pendiente") ?? 0;

        return new AsesoriaDTO
        {
            Id = entity.Id,
            MateriaId = entity.MateriaId,
            MateriaNombre = entity.Materia?.Nombre ?? string.Empty,
            MateriaClave = entity.Materia?.Clave ?? string.Empty,
            AlumnoOferenteId = entity.AlumnoId,
            AlumnoOferenteNombre = entity.Alumno?.Nombre ?? string.Empty,
            FechaHoraInicio = entity.FechaHoraInicio,
            FechaHoraFin = entity.FechaHoraFin,
            Lugar = entity.Lugar,
            CupoMax = entity.CupoMax,
            LugaresDisponibles = Math.Max(0, entity.CupoMax - aceptadas),
            Descripcion = entity.Descripcion,
            Estado = entity.Estado,
            SolicitudesPendientes = pendientes
        };
    }

    public static Asesoria ToEntity(this AsesoriaCreateDTO dto, int alumnoId)
    {
        return new Asesoria
        {
            AlumnoId = alumnoId,
            MateriaId = dto.MateriaId,
            FechaHoraInicio = dto.FechaHoraInicio,
            FechaHoraFin = dto.FechaHoraFin,
            Lugar = dto.Lugar,
            CupoMax = dto.CupoMax,
            Descripcion = dto.Descripcion,
            Estado = "Publicada"
        };
    }

    public static void UpdateEntity(this AsesoriaUpdateDTO dto, Asesoria entity)
    {
        entity.FechaHoraInicio = dto.FechaHoraInicio;
        entity.FechaHoraFin = dto.FechaHoraFin;
        entity.Lugar = dto.Lugar;
        entity.CupoMax = dto.CupoMax;
        entity.Descripcion = dto.Descripcion;
    }
}