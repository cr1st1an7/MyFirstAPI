using GestionCitasMedicas.Data;
using GestionCitasMedicas.Models;
using GestionCitasMedicas.Server.DTOs.Cita;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCitasMedicas.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class CitaController : ControllerBase
    {
        private readonly AplicacionDbContext _contexto;
        public CitaController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCitaById(int id)
        {
            var cita = await _contexto.Citas
                .Include(op=> op.Medico)
                .Include(op => op.Paciente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cita == null)
            {
                return NotFound();
            }

            return Ok(cita);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCitas()
        {
            var citas = await _contexto.Citas
                .Include(op => op.Medico)
                .Include(op => op.Paciente)
                .OrderBy(c => c.FechaHora)
                .Select(c => new CitaListaDTO
                {
                    NombrePaciente = c.Paciente.Nombre,
                    ApellidoPaciente = c.Paciente.Apellido,
                    DNI = c.Paciente.DNI,
                    Telefono = c.Paciente.Telefono,
                    NombreMedicoConEspecialidad = c.Medico.Nombre + " (" + c.Medico.Especialidad + ")",
                    FechaHora = c.FechaHora

                })
                .ToListAsync();

            return Ok(citas);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCita(CitaCreateDTO citaCreateDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //Buscar si el paciente ya existe por DNI
            var paciente = await _contexto.Pacientes
                .FirstOrDefaultAsync(p => p.DNI == citaCreateDTO.DNI);

            if (paciente == null)
            {
                paciente = new Paciente()
                {
                    Nombre = citaCreateDTO.NombrePaciente,
                    Apellido = citaCreateDTO.ApellidoPaciente,
                    DNI = citaCreateDTO.DNI,
                    CorreoElectronico = citaCreateDTO.CorreoElectronico,
                    Telefono = citaCreateDTO.Telefono
                };

                _contexto.Pacientes.Add(paciente);
                await _contexto.SaveChangesAsync();
            }

            var cita = new Cita()
            {
                PacienteId = paciente.Id,
                MedicoId = citaCreateDTO.MedicoId,
                Descripcion = citaCreateDTO.Descripcion,
                FechaHora = citaCreateDTO.FechaHora,
                Estado = Cita.EstadoCita.PROGRAMADA
            };

            _contexto.Citas.Add(cita);
            await _contexto.SaveChangesAsync();

            return Ok(new
            {
                cita.Id,
                cita.Descripcion,
                cita.FechaHora,
                cita.Estado
            });
        }
    }
}
