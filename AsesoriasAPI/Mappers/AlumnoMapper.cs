using AsesoriasAPI.Entities;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Mappers;

public static class AlumnoMapper
{
    public static Alumno ToEntity(this RegistroDTO dto, string passwordHash)
    {
        return new Alumno
        {
            Nombre = dto.Nombre,
            Matricula = dto.Matricula,
            CorreoInst = dto.CorreoInst,
            PasswordHash = passwordHash
        };
    }

    public static AuthResponseDTO ToAuthResponse(this Alumno entity, string accessToken, string refreshToken, DateTime expira)
    {
        return new AuthResponseDTO
        {
            Id = entity.Id,
            Nombre = entity.Nombre,
            Matricula = entity.Matricula,
            CorreoInst = entity.CorreoInst,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiracionAccessToken = expira
        };
    }
}