using GestionCitasMedicas.Data;
using GestionCitasMedicas.Models;
using GestionCitasMedicas.Server.DTOs.Cita;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCitasMedicas.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitaController : Controller
    {
        private readonly AplicacionDbContext _contexto;
        public CitaController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("Medico/{medicoId}")]
        public async Task<IActionResult> GetCitasPorMedico(int medicoId)
        {
            var citas = await _contexto.Citas
                .Where(c => c.MedicoId == medicoId)
                .Include(c => c.Paciente) 
                .Select(c => new CitaDTO
                {
                    Id = c.Id,
                    Paciente = c.Paciente.Nombre + " " + c.Paciente.Apellido,
                    Fecha = c.Fecha.ToString("dd/MM/yyyy"),  
                    Hora = c.Hora,      
                    Estado = c.Estado.ToString(),
                    Observaciones = c.Observaciones
                })
                .ToListAsync();

            return Ok(citas);
        }

        [HttpGet("Paciente/{pacienteId}")]
        public async Task<IActionResult> GetCitasPorPaciente(int pacienteId)
        {
            var paciente = await _contexto.Pacientes.FindAsync(pacienteId);
            if (paciente == null)
                return BadRequest($"No existe un paciente con Id = {pacienteId}");

            var citas = await _contexto.Citas
                .Where(c => c.PacienteId == pacienteId)
                .Include(c => c.Medico)
                .Select(c => new ListaCitasDTO
                {
                    Fecha = c.Fecha,
                    Hora = c.Hora,
                    Medico = c.Medico.NombreConEspecialidad,
                    Estado = c.Estado.ToString()
                })
                .ToListAsync();

            return Ok(citas);
        }

        [HttpPost("ReservarCita")]
        public async Task<IActionResult> ReservarCita(RegistrarCitaDTO registrarCita)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validar que el paciente exista
            var paciente = await _contexto.Pacientes.FindAsync(registrarCita.PacienteId);
            if (paciente == null)
                return BadRequest($"No existe un paciente con Id = {registrarCita.PacienteId}");

            // Validar que el médico exista
            var medico = await _contexto.Medicos.FindAsync(registrarCita.MedicoId);
            if (medico == null)
                return BadRequest($"No existe un médico con Id = {registrarCita.MedicoId}");

            // Crear la cita
            var cita = new Cita
            {
                MedicoId = registrarCita.MedicoId,
                PacienteId = registrarCita.PacienteId,
                Fecha = registrarCita.Fecha,
                Hora = registrarCita.Hora,
                Observaciones = registrarCita.Observaciones,
                Estado = Cita.EstadoCita.PROGRAMADA
            };

            _contexto.Citas.Add(cita);
            await _contexto.SaveChangesAsync();

            return Ok("Cita reservada correctamente");
        }
    }
}
