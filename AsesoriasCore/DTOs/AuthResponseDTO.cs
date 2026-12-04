using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class AuthResponseDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string CorreoInst { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiracionAccessToken { get; set; }
    }
}
