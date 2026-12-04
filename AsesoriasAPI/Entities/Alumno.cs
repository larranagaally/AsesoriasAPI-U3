using System;
using System.Collections.Generic;

namespace AsesoriasAPI.Entities;

public partial class Alumno
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Matricula { get; set; } = null!;

    public string CorreoInst { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public virtual ICollection<Asesoria> Asesoria { get; set; } = new List<Asesoria>();

    public virtual ICollection<Refreshtoken> Refreshtoken { get; set; } = new List<Refreshtoken>();

    public virtual ICollection<Solicitud> Solicitud { get; set; } = new List<Solicitud>();
}
