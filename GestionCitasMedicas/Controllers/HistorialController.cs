using GestionCitasMedicas.Data;
using GestionCitasMedicas.Server.DTOs.Historial;
using GestionCitasMedicas.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCitasMedicas.Server.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class HistorialController : Controller
    {
        private readonly AplicacionDbContext _contexto;
        public HistorialController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> Listar()
        {
            var historiales = await _contexto.Historiales
                .Include(h => h.Paciente)
                .OrderByDescending(h => h.Fecha)
                .Select(h => new HistorialDTO
                {
                    Id = h.Id,
                    Fecha = h.Fecha,
                    Diagnostico = h.Diagnostico,
                    Tratamiento = h.Tratamiento,
                    Paciente = h.Paciente.Nombre + " " + h.Paciente.Apellido
                })
                .ToListAsync();

            return Ok(historiales);
        }

        [HttpPost("Registrar")]
        public async Task<IActionResult> Registrar(RegistrarHistorialDTO registrarHistorialDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar que el médico exista
            var medico = await _contexto.Medicos.FindAsync(registrarHistorialDTO.MedicoId);
            if (medico == null)
                return BadRequest($"No existe un médico con Id = {registrarHistorialDTO.MedicoId}");

            var historial = new Historial
            {
                PacienteId = registrarHistorialDTO.PacienteId,
                MedicoId = registrarHistorialDTO.MedicoId,
                Diagnostico = registrarHistorialDTO.Diagnostico,
                Tratamiento = registrarHistorialDTO.Tratamiento,
                Fecha = DateTime.Now
            };

            _contexto.Historiales.Add(historial);
            await _contexto.SaveChangesAsync();

            return Ok();
        }

    }
}
