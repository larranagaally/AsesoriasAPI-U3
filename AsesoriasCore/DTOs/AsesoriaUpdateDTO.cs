using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class AsesoriaUpdateDTO
    {
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public int CupoMax { get; set; }
        public string? Descripcion { get; set; }
    }
}
