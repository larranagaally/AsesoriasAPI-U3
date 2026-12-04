using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class RegistroDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string CorreoInst { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
