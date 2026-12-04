using AsesoriasAPI.Services;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AsesoriasAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private readonly SolicitudService _service;
    private readonly SolicitudCreateValidator _createValidator;

    public SolicitudesController(
        SolicitudService service,
        SolicitudCreateValidator createValidator)
    {
        _service = service;
        _createValidator = createValidator;
    }

    private int GetUserId()
    {
        var claimId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
        int.TryParse(claimId?.Value, out int userId);
        return userId;
    }


    [HttpGet("mi-agenda")]
    public async Task<ActionResult<List<SolicitudDTO>>> GetMiAgenda()
    {
        var data = await _service.GetMiAgendaAsync(GetUserId());
        return Ok(data);
    }

    [HttpPost]
    public async Task<ActionResult<SolicitudDTO>> Create(SolicitudCreateDTO dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage).ToArray());
        }

        var nueva = await _service.CreateAsync(dto, GetUserId());

        if (nueva == null)
        {
            return BadRequest(new[] { "No se pudo crear la solicitud. Puede que la asesoría esté llena, ya te hayas inscrito, sea tu propia asesoría o haya empalme de horario." });
        }

        return Ok(nueva);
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


    [HttpPatch("{id:int}/aceptar")]
    public async Task<ActionResult<SolicitudDTO>> Aceptar(int id)
    {
        var data = await _service.AceptarAsync(id, GetUserId());

        if (data == null)
        {
            return NotFound();
        }

        return Ok(data);
    }


    [HttpPatch("{id:int}/rechazar")]
    public async Task<ActionResult<SolicitudDTO>> Rechazar(int id)
    {
        var data = await _service.RechazarAsync(id, GetUserId());

        if (data == null)
        {
            return NotFound();
        }

        return Ok(data);
    }
}