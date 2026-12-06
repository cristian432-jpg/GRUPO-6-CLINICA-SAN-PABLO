using System.ComponentModel.DataAnnotations;

namespace ClinicaCitasAPI.DTOs;

public class CrearCitaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID del paciente debe ser mayor que cero.")]
    public int PacienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del médico debe ser mayor que cero.")]
    public int MedicoId { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    public DateTime? FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "El motivo debe tener entre 5 y 200 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}
