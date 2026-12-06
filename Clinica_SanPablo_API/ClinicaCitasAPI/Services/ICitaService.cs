using ClinicaCitasAPI.DTOs;
using ClinicaCitasAPI.Models;

namespace ClinicaCitasAPI.Services;

public interface ICitaService
{
    IEnumerable<Cita> ObtenerTodas();
    Cita? ObtenerPorId(int id);
    Cita Crear(CrearCitaDto datos);
    bool Actualizar(int id, CrearCitaDto datos);
    bool Cancelar(int id);
    bool Eliminar(int id);
    IEnumerable<Paciente> ObtenerPacientes();
    IEnumerable<Medico> ObtenerMedicos();
}
