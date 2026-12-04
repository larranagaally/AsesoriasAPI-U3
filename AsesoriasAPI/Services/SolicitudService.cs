using AsesoriasAPI.Mappers;
using AsesoriasAPI.Repositories;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Services;

public class SolicitudService
{
    public SolicitudService(SolicitudRepository repository, AsesoriaRepository asesoriaRepo)
    {
        Repository = repository;
        AsesoriaRepository = asesoriaRepo;
    }

    public SolicitudRepository Repository { get; }
    public AsesoriaRepository AsesoriaRepository { get; }

    public async Task<List<SolicitudDTO>> GetMiAgendaAsync(int alumnoId)
    {
        var entities = await Repository.GetByAlumnoAsync(alumnoId);
        return entities.Select(e => e.ToDTO()).ToList();
    }

    public async Task<SolicitudDTO?> CreateAsync(SolicitudCreateDTO dto, int alumnoId)
    {
        var asesoria = await AsesoriaRepository.GetFullByIdAsync(dto.AsesoriaId);
        if (asesoria == null) return null;
        if (asesoria.Estado == "Cancelada" || asesoria.Estado == "Realizada") return null;
        if (asesoria.AlumnoId == alumnoId) return null;

        if (await Repository.YaTieneSolicitudActivaAsync(alumnoId, dto.AsesoriaId)) return null;

        var aceptadas = asesoria.Solicitud.Count(s => s.Estado == "Aceptada");
        if (aceptadas >= asesoria.CupoMax) return null;

        if (await Repository.TieneEmpalmeAsistenteAsync(alumnoId, asesoria.FechaHoraInicio, asesoria.FechaHoraFin))
            return null;

        var entity = dto.ToEntity(alumnoId);
        await Repository.AddAsync(entity);

        var completa = await Repository.GetFullByIdAsync(entity.Id);
        return completa?.ToDTO();
    }

    public async Task<bool> CancelarAsync(int id, int alumnoId)
    {
        var entity = await Repository.GetFullByIdAsync(id);
        if (entity == null) return false;
        if (entity.AlumnoSoli != alumnoId) return false;
        if (entity.Estado == "Cancelada" || entity.Estado == "Rechazada") return false;

        entity.Estado = "Cancelada";

        var asesoria = await AsesoriaRepository.GetFullByIdAsync(entity.AsesoriaId);
        if (asesoria != null && asesoria.Estado == "Llena")
        {
            asesoria.Estado = "Publicada";
            await AsesoriaRepository.UpdateAsync(asesoria);
        }

        await Repository.UpdateAsync(entity);
        return true;
    }

    public async Task<SolicitudDTO?> AceptarAsync(int id, int alumnoId)
    {
        var entity = await Repository.GetFullByIdAsync(id);
        if (entity == null) return null;
        if (entity.Asesoria.AlumnoId != alumnoId) return null;
        if (entity.Estado != "Pendiente") return null;

        var aceptadas = entity.Asesoria.Solicitud.Count(s => s.Estado == "Aceptada");
        if (aceptadas >= entity.Asesoria.CupoMax) return null;

        entity.Estado = "Aceptada";

        if (aceptadas + 1 >= entity.Asesoria.CupoMax)
            entity.Asesoria.Estado = "Llena";

        await Repository.UpdateAsync(entity);
        return entity.ToDTO();
    }

    public async Task<SolicitudDTO?> RechazarAsync(int id, int alumnoId)
    {
        var entity = await Repository.GetFullByIdAsync(id);
        if (entity == null) return null;
        if (entity.Asesoria.AlumnoId != alumnoId) return null;
        if (entity.Estado != "Pendiente") return null;

        entity.Estado = "Rechazada";
        await Repository.UpdateAsync(entity);
        return entity.ToDTO();
    }
}