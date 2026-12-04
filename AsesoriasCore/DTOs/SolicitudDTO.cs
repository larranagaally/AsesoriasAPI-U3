using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class SolicitudDTO
    {
        public int Id { get; set; }
        public int AsesoriaId { get; set; }
        public string MateriaNombre { get; set; } = string.Empty;
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public int AlumnoSoliId { get; set; }
        public string AlumnoSoliNombre { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaSolicitud { get; set; }
    }
}
