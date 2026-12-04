using AsesoriasAPI.Data;
using AsesoriasAPI.Entities;

namespace AsesoriasAPI.Repositories;

public class AlumnoRepository : GenericRepository<Alumno>
{
  
    public AlumnoRepository(PlataformaAsesoriasContext context) : base(context) { }
    public Alumno? GetByCorreo(string correo)
    {
        return _dbSet.FirstOrDefault(a => a.CorreoInst == correo);
    }

    public bool ExisteCorreo(string correo)
    {
        return _dbSet.Any(a => a.CorreoInst == correo);
    }

    public bool ExisteMatricula(string matricula)
    {
        return _dbSet.Any(a => a.Matricula == matricula);
    }
}