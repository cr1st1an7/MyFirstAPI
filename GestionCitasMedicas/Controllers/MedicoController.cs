using GestionCitasMedicas.Data;
using GestionCitasMedicas.Models;
using GestionCitasMedicas.Server.DTOs.Medico;
using GestionCitasMedicas.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCitasMedicas.Server.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class MedicoController : Controller
    {
        private readonly AplicacionDbContext _contexto;
        public MedicoController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMedicoById(int id)
        {
            var medico = await _contexto.Medicos
                .Include(m => m.Usuario)
                .Where(m => m.Id == id)
                .Select(m => new CrearMedicosDTO
                {
                    Id = m.Id,
                    UsuarioId = m.UsuarioId,
                    Nombre = m.Nombre,
                    Especialidad = m.Especialidad,
                    Email = m.Email,
                    Telefono = m.Telefono,
                    NombreUsuario = m.Usuario.NombreUsuario,
                    Contraseña = m.Usuario.Contraseña
                })
                .FirstOrDefaultAsync();

            if (medico == null)
                return NotFound();
            
            return Ok(medico);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMedicos()
        {
            var medicos = await _contexto.Medicos
                .Select(m => new ListaMedicosDTO
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    Email = m.Email,
                    Especialidad = m.Especialidad,
                    Telefono = m.Telefono
                })
                .ToListAsync();

            return Ok(medicos);
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> ListarMedicos()
        {
            var medicos = await _contexto.Medicos
                .Select(m => new MedicoSelectDTO
                {
                    Id = m.Id,
                    NombreCompleto = m.Nombre + " " + m.Especialidad
                })
                .ToListAsync();

            return Ok(medicos);
        }

        [HttpPost("CrearMedico")]
        public async Task<IActionResult> CreateMedico(CrearMedicosDTO crearMedicosDTO)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            // Validar que el email no esté repetido
            var existeEmail = await _contexto.Medicos
                .AnyAsync(m => m.Email == crearMedicosDTO.Email);

            if (existeEmail)
                return BadRequest("El email ya está registrado.");

            var usuario = new Usuario
            {
                NombreUsuario = crearMedicosDTO.NombreUsuario,
                Contraseña = crearMedicosDTO.Contraseña,
                Nombre = crearMedicosDTO.Nombre,
                Rol = "Medico",
                Email = crearMedicosDTO.Email
            };
            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();

            var medico = new Medico
            {
                Nombre = crearMedicosDTO.Nombre,
                Especialidad = crearMedicosDTO.Especialidad,
                Telefono = crearMedicosDTO.Telefono,
                Email = crearMedicosDTO.Email,
                UsuarioId = usuario.Id
            };
            _contexto.Medicos.Add(medico);
            await _contexto.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("ActualizarMedico/{id:int}")]
        public async Task<IActionResult> UpdateMedico(int id, CrearMedicosDTO medicoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var medico = await _contexto.Medicos
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medico == null)
                return NotFound("Médico no encontrado");

            if (await _contexto.Medicos.AnyAsync(m => m.Email == medicoDto.Email && m.Id != id))
                return BadRequest("El email ya está registrado.");

            medico.Nombre = medicoDto.Nombre;
            medico.Especialidad = medicoDto.Especialidad;
            medico.Telefono = medicoDto.Telefono;
            medico.Email = medicoDto.Email;

            // Actualizar datos del usuario relacionado
            if (medico.Usuario != null)
            {
                medico.Usuario.NombreUsuario = medicoDto.NombreUsuario;
                medico.Usuario.Contraseña = medicoDto.Contraseña;
                medico.Usuario.Nombre = medicoDto.Nombre;
                medico.Usuario.Email = medicoDto.Email;
            }

            await _contexto.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("ActualizarPerfil/{id:int}")]
        public async Task<IActionResult> UpdateMedicoPerfil(int id, ActualizarPerfilMedicoDTO actualizarPerfil)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var medico = await _contexto.Medicos
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medico == null)
                return NotFound("Médico no encontrado");

            // Validar email duplicado
            if (await _contexto.Medicos.AnyAsync(m => m.Email == actualizarPerfil.Email && m.Id != id))
                return BadRequest("El email ya está registrado.");

            medico.Nombre = actualizarPerfil.Nombre;
            medico.Telefono = actualizarPerfil.Telefono;
            medico.Email = actualizarPerfil.Email;

            // Actualizar también en Usuario (para consistencia)
            if (medico.Usuario != null)
            {
                medico.Usuario.Nombre = actualizarPerfil.Nombre;
                medico.Usuario.Email = actualizarPerfil.Email;
            }

            await _contexto.SaveChangesAsync();

            return Ok("Perfil actualizado correctamente");
        }

        [HttpDelete("EliminarMedico/{id:int}")]
        public async Task<IActionResult> DeleteMedico(int id)
        {
            var medico = await _contexto.Medicos
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medico == null)
                return NotFound("Médico no encontrado");

            // Eliminar historiales asociados a este médico
            var historiales = _contexto.Historiales.Where(h => h.MedicoId == medico.Id);
            _contexto.Historiales.RemoveRange(historiales);

            // Eliminar citas asignadas a este médico
            var citas = _contexto.Citas.Where(c => c.MedicoId == medico.Id);
            _contexto.Citas.RemoveRange(citas);
            
            // Eliminar el médico y su usuario
            _contexto.Medicos.Remove(medico);

            if (medico.Usuario != null)
                _contexto.Usuarios.Remove(medico.Usuario);

            await _contexto.SaveChangesAsync();

            return Ok("Médico eliminado correctamente");
        }
    }
}
