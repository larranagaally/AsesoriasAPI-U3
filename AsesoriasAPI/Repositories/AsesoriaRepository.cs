using AsesoriasAPI.Data;
using AsesoriasAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories;

public class AsesoriaRepository : GenericRepository<Asesoria>
{
    public AsesoriaRepository(PlataformaAsesoriasContext context) : base(context) { }

    public async Task<List<Asesoria>> GetByUserAsync(int alumnoId)
    {
        return await _dbSet
            .Include(a => a.Materia)
            .Include(a => a.Alumno)
            .Include(a => a.Solicitud)
            .Where(a => a.AlumnoId == alumnoId)
            .OrderByDescending(a => a.FechaHoraInicio)
            .ToListAsync();
    }

    public async Task<List<Asesoria>> GetDisponiblesAsync(int? materiaId, DateTime? fecha)
    {
        var query = _dbSet
            .Include(a => a.Materia)
            .Include(a => a.Alumno)
            .Include(a => a.Solicitud)
            .Where(a => a.Estado == "Publicada");

        if (materiaId.HasValue)
            query = query.Where(a => a.MateriaId == materiaId.Value);

        if (fecha.HasValue)
            query = query.Where(a => a.FechaHoraInicio.Date == fecha.Value.Date);

        return await query.OrderBy(a => a.FechaHoraInicio).ToListAsync();
    }

    public async Task<Asesoria?> GetFullByIdAsync(int id)
    {
        return await _dbSet
            .Include(a => a.Materia)
            .Include(a => a.Alumno)
            .Include(a => a.Solicitud)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> TieneEmpalmeOferenteAsync(int alumnoId, DateTime inicio, DateTime fin, int? excluirId = null)
    {
        return await _dbSet.AnyAsync(a =>
            a.AlumnoId == alumnoId &&
            (!excluirId.HasValue || a.Id != excluirId.Value) &&
            a.Estado != "Cancelada" &&
            a.Estado != "Realizada" &&
            a.FechaHoraInicio < fin &&
            a.FechaHoraFin > inicio);
    }
}