using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class AsesoriaDTO
    {
        public int Id { get; set; }
        public int MateriaId { get; set; }
        public string MateriaNombre { get; set; } = string.Empty;
        public string MateriaClave { get; set; } = string.Empty;
        public int AlumnoOferenteId { get; set; }
        public string AlumnoOferenteNombre { get; set; } = string.Empty;
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public int CupoMax { get; set; }
        public int LugaresDisponibles { get; set; }
        public string? Descripcion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int SolicitudesPendientes { get; set; }
    }
}
