using ClinicaCitasAPI.DTOs;
using ClinicaCitasAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaCitasAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CitasController : ControllerBase
{
    private readonly ICitaService _service;
    public CitasController(ICitaService service) => _service = service;

    /// <summary>Obtiene todas las citas registradas.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ObtenerTodas() => Ok(_service.ObtenerTodas());

    /// <summary>Obtiene una cita por su identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObtenerPorId(int id)
    {
        var cita = _service.ObtenerPorId(id);
        return cita is null ? NotFound(new { mensaje = $"No se encontró la cita con ID {id}." }) : Ok(cita);
    }

    /// <summary>Registra una nueva cita.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Crear([FromBody] CrearCitaDto datos)
    {
        var cita = _service.Crear(datos);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cita.Id }, cita);
    }

    /// <summary>Actualiza los datos de una cita programada.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Actualizar(int id, [FromBody] CrearCitaDto datos)
    {
        if (!_service.Actualizar(id, datos))
            return NotFound(new { mensaje = $"No se encontró la cita con ID {id}." });
        return Ok(_service.ObtenerPorId(id));
    }

    /// <summary>Cambia el estado de una cita a Cancelada sin borrarla.</summary>
    [HttpPatch("{id:int}/cancelar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Cancelar(int id)
    {
        if (!_service.Cancelar(id))
            return NotFound(new { mensaje = $"No se encontró la cita con ID {id}." });
        return Ok(_service.ObtenerPorId(id));
    }

    /// <summary>Elimina definitivamente una cita de la lista en memoria.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Eliminar(int id)
    {
        if (!_service.Eliminar(id))
            return NotFound(new { mensaje = $"No se encontró la cita con ID {id}." });
        return Ok(new { mensaje = "La cita fue eliminada correctamente." });
    }

    /// <summary>Lista los pacientes de ejemplo disponibles en memoria.</summary>
    [HttpGet("pacientes")]
    public IActionResult ObtenerPacientes() => Ok(_service.ObtenerPacientes());

    /// <summary>Lista los médicos de ejemplo disponibles en memoria.</summary>
    [HttpGet("medicos")]
    public IActionResult ObtenerMedicos() => Ok(_service.ObtenerMedicos());
}
