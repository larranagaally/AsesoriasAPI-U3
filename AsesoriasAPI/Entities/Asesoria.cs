using System;
using System.Collections.Generic;

namespace AsesoriasAPI.Entities;

public partial class Asesoria
{
    public int Id { get; set; }

    public int AlumnoId { get; set; }

    public int MateriaId { get; set; }

    public DateTime FechaHoraInicio { get; set; }

    public DateTime FechaHoraFin { get; set; }

    public string Lugar { get; set; } = null!;

    public int CupoMax { get; set; }

    public string? Descripcion { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Alumno Alumno { get; set; } = null!;

    public virtual Materia Materia { get; set; } = null!;

    public virtual ICollection<Solicitud> Solicitud { get; set; } = new List<Solicitud>();
}
