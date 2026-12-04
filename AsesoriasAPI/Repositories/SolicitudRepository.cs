using AsesoriasAPI.Data;
using AsesoriasAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories;

public class SolicitudRepository : GenericRepository<Solicitud>
{
    public SolicitudRepository(PlataformaAsesoriasContext context) : base(context) { }

    public async Task<List<Solicitud>> GetByAlumnoAsync(int alumnoId)
    {
        return await _dbSet
            .Include(s => s.Asesoria).ThenInclude(a => a.Materia)
            .Include(s => s.AlumnoSoliNavigation)
            .Where(s => s.AlumnoSoli == alumnoId)
            .OrderByDescending(s => s.Asesoria.FechaHoraInicio)
            .ToListAsync();
    }

    public async Task<Solicitud?> GetFullByIdAsync(int id)
    {
        return await _dbSet
            .Include(s => s.Asesoria).ThenInclude(a => a.Materia)
            .Include(s => s.Asesoria).ThenInclude(a => a.Solicitud)
            .Include(s => s.AlumnoSoliNavigation)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<bool> YaTieneSolicitudActivaAsync(int alumnoId, int asesoriaId)
    {
        return await _dbSet.AnyAsync(s =>
            s.AlumnoSoli == alumnoId &&
            s.AsesoriaId == asesoriaId &&
            (s.Estado == "Pendiente" || s.Estado == "Aceptada"));
    }

    public async Task<bool> TieneEmpalmeAsistenteAsync(int alumnoId, DateTime inicio, DateTime fin)
    {
        return await _dbSet.AnyAsync(s =>
            s.AlumnoSoli == alumnoId &&
            s.Estado == "Aceptada" &&
            s.Asesoria.FechaHoraInicio < fin &&
            s.Asesoria.FechaHoraFin > inicio);
    }
}