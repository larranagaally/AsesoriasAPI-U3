using AsesoriasAPI.Services;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Mvc;

namespace AsesoriasAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _service;
    private readonly RegistroValidator _registroValidator;
    private readonly LoginValidator _loginValidator;

    public AuthController(UserService service, RegistroValidator registroValidator, LoginValidator loginValidator)
    {
        _service = service;
        _registroValidator = registroValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registro(RegistroDTO dto)
    {
        var validationResult = _registroValidator.Validate(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));

        var result = await _service.Register(dto);
        if (result == null)
            return BadRequest(new[] { "El correo o la matrícula ya están registrados." });

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var validationResult = _loginValidator.Validate(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));

        var token = await _service.Login(dto);
        if (token == null)
            return BadRequest(new[] { "El usuario o contraseña son incorrectos." });

        return Ok(token);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequestDTO dto)
    {
        var result = await _service.Refresh(dto);
        if (result == null)
            return BadRequest(new[] { "Refresh token inválido o expirado." });

        return Ok(result);
    }
}