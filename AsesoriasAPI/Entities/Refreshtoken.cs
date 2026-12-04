using System;
using System.Collections.Generic;

namespace AsesoriasAPI.Entities;

public partial class Refreshtoken
{
    public int Id { get; set; }

    public int AlumnoId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime FechaExpiracion { get; set; }

    public bool Revocado { get; set; }

    public virtual Alumno Alumno { get; set; } = null!;
}
