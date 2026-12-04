using System;
using System.Collections.Generic;

namespace AsesoriasAPI.Entities;

public partial class Materia
{
    public int Id { get; set; }

    public string Clave { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Asesoria> Asesoria { get; set; } = new List<Asesoria>();
}
