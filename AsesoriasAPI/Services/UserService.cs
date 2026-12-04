using AsesoriasAPI.Mappers;
using AsesoriasAPI.Repositories;
using AsesoriasCore.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AsesoriasAPI.Services;

public class UserService
{
    private readonly IConfiguration configuration;

    public UserService(AlumnoRepository repository, RefreshTokenRepository refreshRepo, IConfiguration configuration)
    {
        Repository = repository;
        RefreshRepository = refreshRepo;
        this.configuration = configuration;
    }

    public AlumnoRepository Repository { get; }
    public RefreshTokenRepository RefreshRepository { get; }

    public async Task<AuthResponseDTO?> Register(RegistroDTO dto)
    {
        if (Repository.ExisteCorreo(dto.CorreoInst)) return null;
        if (Repository.ExisteMatricula(dto.Matricula)) return null;

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var entity = dto.ToEntity(passwordHash);

        await Repository.AddAsync(entity);

        return await GenerarTokens(entity);
    }

    public async Task<AuthResponseDTO?> Login(LoginDTO dto)
    {
        var alumno = Repository.GetByCorreo(dto.CorreoInst);
        if (alumno == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, alumno.PasswordHash))
            return null;

        return await GenerarTokens(alumno);
    }

    public async Task<AuthResponseDTO?> Refresh(RefreshTokenRequestDTO dto)
    {
        var stored = await RefreshRepository.GetByTokenAsync(dto.RefreshToken);
        if (stored == null || stored.Revocado || stored.FechaExpiracion < DateTime.UtcNow)
            return null;

        stored.Revocado = true;
        await RefreshRepository.UpdateAsync(stored);

        return await GenerarTokens(stored.Alumno);
    }

    private async Task<AuthResponseDTO> GenerarTokens(Entities.Alumno alumno)
    {
        var jwt = configuration.GetSection("JwtSettings");
        var key = Encoding.UTF8.GetBytes(jwt["SecretKey"]!);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, alumno.Id.ToString()),
            new Claim(ClaimTypes.Name, alumno.Nombre),
            new Claim(ClaimTypes.Email, alumno.CorreoInst)
        };

        var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);
        var expira = DateTime.UtcNow.AddMinutes(15);

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expira,
            signingCredentials: creds);
        var refresh = new Entities.Refreshtoken
        {
            AlumnoId = alumno.Id,
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            FechaExpiracion = DateTime.UtcNow.AddDays(7),
            Revocado = false
        };



        await RefreshRepository.AddAsync(refresh);

        return alumno.ToAuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            refresh.Token,
            expira);
    }
}