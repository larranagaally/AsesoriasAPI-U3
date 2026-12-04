using AsesoriasAPI.Mappers;
using AsesoriasAPI.Repositories;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Services;

public class AsesoriaService
{
    public AsesoriaService(AsesoriaRepository repository)
    {
        Repository = repository;
    }

    public AsesoriaRepository Repository { get; }

    public async Task<List<AsesoriaDTO>> GetDisponiblesAsync(int? materiaId, DateTime? fecha)
    {
        var entities = await Repository.GetDisponiblesAsync(materiaId, fecha);
        return entities.Select(e => e.ToDTO()).ToList();
    }

    public async Task<List<AsesoriaDTO>> GetMisAsesoriasAsync(int alumnoId)
    {
        var entities = await Repository.GetByUserAsync(alumnoId);
        return entities.Select(e => e.ToDTO()).ToList();
    }

    public async Task<AsesoriaDTO?> CreateAsync(AsesoriaCreateDTO dto, int alumnoId)
    {
        if (await Repository.TieneEmpalmeOferenteAsync(alumnoId, dto.FechaHoraInicio, dto.FechaHoraFin))
            return null;

        var entity = dto.ToEntity(alumnoId);
        await Repository.AddAsync(entity);

        var completa = await Repository.GetFullByIdAsync(entity.Id);
        return completa?.ToDTO();
    }

    public async Task<AsesoriaDTO?> UpdateAsync(int id, AsesoriaUpdateDTO dto, int alumnoId)
    {
        var entity = await Repository.GetFullByIdAsync(id);
        if (entity == null) return null;
        if (entity.AlumnoId != alumnoId) return null;
        if (entity.Estado == "Cancelada" || entity.Estado == "Realizada") return null;

        if (await Repository.TieneEmpalmeOferenteAsync(alumnoId, dto.FechaHoraInicio, dto.FechaHoraFin, id))
            return null;

        dto.UpdateEntity(entity);
        await Repository.UpdateAsync(entity);

        return entity.ToDTO();
    }

    public async Task<bool> CancelarAsync(int id, int alumnoId)
    {
        var entity = await Repository.GetFullByIdAsync(id);
        if (entity == null) return false;
        if (entity.AlumnoId != alumnoId) return false;
        if (entity.Estado == "Realizada") return false;

        entity.Estado = "Cancelada";

        foreach (var s in entity.Solicitud.Where(s => s.Estado == "Pendiente" || s.Estado == "Aceptada"))
            s.Estado = "Cancelada";

        await Repository.UpdateAsync(entity);
        return true;
    }

    public async Task<bool> MarcarRealizadaAsync(int id, int alumnoId)
    {
        var entity = await Repository.GetFullByIdAsync(id);
        if (entity == null) return false;
        if (entity.AlumnoId != alumnoId) return false;
        if (entity.Estado == "Cancelada") return false;

        entity.Estado = "Realizada";
        await Repository.UpdateAsync(entity);
        return true;
    }
}