using System;
using System.Collections.Generic;

namespace AsesoriasAPI.Entities;

public partial class Solicitud
{
    public int Id { get; set; }

    public int AsesoriaId { get; set; }

    public int AlumnoSoli { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Alumno AlumnoSoliNavigation { get; set; } = null!;

    public virtual Asesoria Asesoria { get; set; } = null!;
}
