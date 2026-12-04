using AsesoriasAPI.Services;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AsesoriasAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/asesorias")]
public class AsesoriasController : ControllerBase
{
    private readonly AsesoriaService _service;
    private readonly AsesoriaCreateValidator _createValidator;
    private readonly AsesoriaUpdateValidator _updateValidator;

    public AsesoriasController(
        AsesoriaService service,
        AsesoriaCreateValidator createValidator,
        AsesoriaUpdateValidator updateValidator)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    private int GetUserId()
    {
        var claimId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
        int.TryParse(claimId?.Value, out int userId);
        return userId;
    }


    [HttpGet("disponibles")]
    public async Task<ActionResult<List<AsesoriaDTO>>> GetDisponibles([FromQuery] int? materiaId, [FromQuery] DateTime? fecha)
    {
        var data = await _service.GetDisponiblesAsync(materiaId, fecha);
        return Ok(data);
    }


    [HttpGet("mis-asesorias")]
    public async Task<ActionResult<List<AsesoriaDTO>>> GetMisAsesorias()
    {
        var data = await _service.GetMisAsesoriasAsync(GetUserId());
        return Ok(data);
    }


    [HttpPost]
    public async Task<ActionResult<AsesoriaDTO>> Create(AsesoriaCreateDTO dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage).ToArray());
        }

        var nuevo = await _service.CreateAsync(dto, GetUserId());

        if (nuevo == null)
        {
            return BadRequest(new[] { "No se pudo publicar la asesoría. Revisa si hay empalme de horarios." });
        }

        return Ok(nuevo);
    }


    [HttpPut("{id:int}")]
    public async Task<ActionResult<AsesoriaDTO>> Update(int id, AsesoriaUpdateDTO dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage).ToArray());
        }

        var data = await _service.UpdateAsync(id, dto, GetUserId());

        if (data == null)
        {
            return NotFound();
        }

        return Ok(data);
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var data = await _service.CancelarAsync(id, GetUserId());

        if (!data)
        {
            return NotFound();
        }

        return Ok();
    }


    [HttpPatch("{id:int}/realizada")]
    public async Task<IActionResult> MarcarRealizada(int id)
    {
        var data = await _service.MarcarRealizadaAsync(id, GetUserId());

        if (!data)
        {
            return NotFound();
        }

        return Ok();
    }
}