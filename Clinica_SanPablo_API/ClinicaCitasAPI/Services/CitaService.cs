using ClinicaCitasAPI.DTOs;
using ClinicaCitasAPI.Models;

namespace ClinicaCitasAPI.Services;

public class CitaService : ICitaService
{
    private readonly List<Cita> _citas = new();
    private readonly List<Paciente> _pacientes = new()
    {
        new() { Id = 1, Nombre = "Ana Torres", Documento = "45871236", Telefono = "987654321" },
        new() { Id = 2, Nombre = "Carlos Mendoza", Documento = "71234568", Telefono = "986123456" },
        new() { Id = 3, Nombre = "Lucía Ramírez", Documento = "73456129", Telefono = "985222333" }
    };
    private readonly List<Medico> _medicos = new()
    {
        new() { Id = 1, Nombre = "Dr. Luis Ramos", Especialidad = "Medicina general" },
        new() { Id = 2, Nombre = "Dra. Carla Ruiz", Especialidad = "Pediatría" },
        new() { Id = 3, Nombre = "Dr. Jorge Salas", Especialidad = "Cardiología" }
    };
    private int _siguienteId = 1;

    public IEnumerable<Cita> ObtenerTodas() => _citas;
    public Cita? ObtenerPorId(int id) => _citas.FirstOrDefault(c => c.Id == id);
    public IEnumerable<Paciente> ObtenerPacientes() => _pacientes;
    public IEnumerable<Medico> ObtenerMedicos() => _medicos;

    public Cita Crear(CrearCitaDto datos)
    {
        ValidarReferenciasYFecha(datos);
        var paciente = _pacientes.First(p => p.Id == datos.PacienteId);
        var medico = _medicos.First(m => m.Id == datos.MedicoId);

        if (_citas.Any(c => c.MedicoId == datos.MedicoId &&
                            c.FechaHora == datos.FechaHora &&
                            c.Estado == "Programada"))
            throw new ArgumentException("El médico ya tiene una cita programada en esa fecha y hora.");

        var cita = new Cita
        {
            Id = _siguienteId++,
            PacienteId = paciente.Id,
            PacienteNombre = paciente.Nombre,
            MedicoId = medico.Id,
            MedicoNombre = medico.Nombre,
            FechaHora = datos.FechaHora!.Value,
            Motivo = datos.Motivo.Trim(),
            Estado = "Programada"
        };
        _citas.Add(cita);
        return cita;
    }

    public bool Actualizar(int id, CrearCitaDto datos)
    {
        var cita = ObtenerPorId(id);
        if (cita is null) return false;
        if (cita.Estado == "Cancelada")
            throw new ArgumentException("No se puede actualizar una cita cancelada.");

        ValidarReferenciasYFecha(datos);
        var paciente = _pacientes.First(p => p.Id == datos.PacienteId);
        var medico = _medicos.First(m => m.Id == datos.MedicoId);

        if (_citas.Any(c => c.Id != id && c.MedicoId == datos.MedicoId &&
                            c.FechaHora == datos.FechaHora && c.Estado == "Programada"))
            throw new ArgumentException("El médico ya tiene otra cita programada en esa fecha y hora.");

        cita.PacienteId = paciente.Id;
        cita.PacienteNombre = paciente.Nombre;
        cita.MedicoId = medico.Id;
        cita.MedicoNombre = medico.Nombre;
        cita.FechaHora = datos.FechaHora!.Value;
        cita.Motivo = datos.Motivo.Trim();
        return true;
    }

    public bool Cancelar(int id)
    {
        var cita = ObtenerPorId(id);
        if (cita is null) return false;
        if (cita.Estado == "Cancelada")
            throw new ArgumentException("La cita ya se encuentra cancelada.");
        cita.Estado = "Cancelada";
        return true;
    }

    public bool Eliminar(int id)
    {
        var cita = ObtenerPorId(id);
        if (cita is null) return false;
        _citas.Remove(cita);
        return true;
    }

    private void ValidarReferenciasYFecha(CrearCitaDto datos)
    {
        if (!_pacientes.Any(p => p.Id == datos.PacienteId))
            throw new ArgumentException("El paciente indicado no existe. Consulte GET /api/citas/pacientes.");
        if (!_medicos.Any(m => m.Id == datos.MedicoId))
            throw new ArgumentException("El médico indicado no existe. Consulte GET /api/citas/medicos.");
        if (datos.FechaHora is null || datos.FechaHora.Value <= DateTime.Now)
            throw new ArgumentException("La fecha y hora de la cita deben ser posteriores a la fecha actual.");
    }
}
