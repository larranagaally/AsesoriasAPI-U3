using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class AsesoriaCreateDTO
    {
        public int MateriaId { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public int CupoMax { get; set; }
        public string? Descripcion { get; set; }
    }
}
