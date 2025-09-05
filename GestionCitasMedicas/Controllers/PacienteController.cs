using GestionCitasMedicas.Data;
using GestionCitasMedicas.Models;
using GestionCitasMedicas.Server.DTOs.Medico;
using GestionCitasMedicas.Server.DTOs.Paciente;
using GestionCitasMedicas.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCitasMedicas.Server.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class PacienteController : Controller
    {
        private readonly AplicacionDbContext _contexto;
        public PacienteController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPacienteById(int id)
        {
            var paciente = await _contexto.Pacientes
                .Include(p => p.Usuario)
                .Where(p => p.Id == id)
                .Select(p => new EditarPacienteDTO
                {
                    Id = p.Id,
                    UsuarioId = p.UsuarioId,
                    Nombre = p.Nombre,
                    Apellido = p.Apellido,
                    DNI = p.DNI,
                    Telefono = p.Telefono,
                    Email = p.Email,
                    NombreUsuario = p.Usuario.NombreUsuario,
                    Contraseña = p.Usuario.Contraseña
                })
                .FirstOrDefaultAsync();

            if (paciente == null)
                return NotFound();

            return Ok(paciente);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPacientes()
        {
            var pacientes = await _contexto.Pacientes
                .Select(p => new ListaPacientesDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Apellido = p.Apellido,
                    DNI = p.DNI,
                    Email = p.Email,
                    Telefono = p.Telefono
                })
                .ToListAsync();

            return Ok(pacientes);
        }

        [HttpGet("Listar")]
        public async Task<IActionResult> ListarPacientes()
        {
            var pacientes = await _contexto.Pacientes
                .Select(p => new PacienteSelectDTO
                {
                    Id = p.Id,
                    NombreCompleto = p.Nombre + " " + p.Apellido
                })
                .ToListAsync();

            return Ok(pacientes);
        }

        [HttpPost("CrearPaciente")]
        public async Task<IActionResult> CreatePaciente(CrearPacienteDTO crearPacienteDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _contexto.Usuarios.AnyAsync(u => u.NombreUsuario == crearPacienteDTO.NombreUsuario))
                return Conflict(new { error = "El nombre de usuario ya está en uso." });

            if (await _contexto.Usuarios.AnyAsync(u => u.Email == crearPacienteDTO.Email))
                return Conflict(new { error = "El email ya está en uso." });

            if (await _contexto.Pacientes.AnyAsync(p => p.DNI == crearPacienteDTO.DNI))
                return Conflict(new { error = "Ya existe un paciente con este DNI." });

            var usuario = new Usuario
            {
                NombreUsuario = crearPacienteDTO.NombreUsuario,
                Contraseña = crearPacienteDTO.Contraseña,
                Nombre = crearPacienteDTO.Nombre,
                Email = crearPacienteDTO.Email,
                Rol = "Paciente"
            };

            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();

            var paciente = new Paciente
            {
                Nombre = crearPacienteDTO.Nombre,
                Apellido = crearPacienteDTO.Apellido,
                DNI = crearPacienteDTO.DNI,
                Telefono = crearPacienteDTO.Telefono,
                Email = crearPacienteDTO.Email,
                UsuarioId = usuario.Id
            };

            _contexto.Pacientes.Add(paciente);
            await _contexto.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("ActualizarPaciente/{id:int}")]
        public async Task<IActionResult> UpdatePaciente(int id, EditarPacienteDTO editarDto)
        {
            var paciente = await _contexto.Pacientes
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paciente == null) 
                return NotFound();

            if (await _contexto.Pacientes.AnyAsync(p => p.DNI == editarDto.DNI && p.Id != id))
                return Conflict(new { error = "Ya existe otro paciente con este DNI." });

            if (await _contexto.Usuarios.AnyAsync(u => u.Email == editarDto.Email && u.Id != paciente.UsuarioId))
                return Conflict(new { error = "El email ya está en uso por otro usuario." });

            if (await _contexto.Usuarios.AnyAsync(u => u.NombreUsuario == editarDto.NombreUsuario && u.Id != paciente.UsuarioId))
                return Conflict(new { error = "El nombre de usuario ya está en uso." });

            paciente.Nombre = editarDto.Nombre;
            paciente.Apellido = editarDto.Apellido;
            paciente.DNI = editarDto.DNI;
            paciente.Telefono = editarDto.Telefono;
            paciente.Email = editarDto.Email;

            if (paciente.Usuario != null)
            {
                paciente.Usuario.NombreUsuario = editarDto.NombreUsuario;
                paciente.Usuario.Contraseña = editarDto.Contraseña;
                paciente.Usuario.Email = editarDto.Email;
            }

            await _contexto.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("ActualizarPerfil/{id:int}")]
        public async Task<IActionResult> UpdatePacientePerfil(int id, ActualizarPerfilPacienteDTO actualizarPerfil)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var paciente = await _contexto.Pacientes
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paciente == null)
                return NotFound("Paciente no encontrado");

            // Validar DNI duplicado
            if (await _contexto.Pacientes.AnyAsync(p => p.DNI == actualizarPerfil.Dni && p.Id != id))
                return BadRequest("El DNI ya está registrado por otro paciente.");

            // Validar Email duplicado 
            if (!string.IsNullOrEmpty(actualizarPerfil.Email) &&
                await _contexto.Pacientes.AnyAsync(p => p.Email == actualizarPerfil.Email && p.Id != id))
                return BadRequest("El email ya está registrado por otro paciente.");

            // Actualizar datos principales
            paciente.Nombre = actualizarPerfil.Nombre;
            paciente.Apellido = actualizarPerfil.Apellido;
            paciente.DNI = actualizarPerfil.Dni;
            paciente.Email = actualizarPerfil.Email;
            paciente.Telefono = actualizarPerfil.Telefono;

            // Si también tiene Usuario asociado, mantener consistencia
            if (paciente.Usuario != null)
            {
                paciente.Usuario.Nombre = $"{actualizarPerfil.Nombre} {actualizarPerfil.Apellido}";
                paciente.Usuario.Email = actualizarPerfil.Email;
            }

            await _contexto.SaveChangesAsync();

            return Ok("Perfil de paciente actualizado correctamente");
        }

        [HttpDelete("EliminarPaciente/{id:int}")]
        public async Task<IActionResult> EliminarPaciente(int id)
        {
            var paciente = await _contexto.Pacientes.FindAsync(id);
            if (paciente == null) return NotFound();

            var usuario = await _contexto.Usuarios.FindAsync(paciente.UsuarioId);

            // Eliminar historiales asociados
            var historiales = _contexto.Historiales.Where(h => h.PacienteId == paciente.Id);
            _contexto.Historiales.RemoveRange(historiales);

            // Eliminar paciente
            _contexto.Pacientes.Remove(paciente);

            // Eliminar usuario asociado
            if (usuario != null)
                _contexto.Usuarios.Remove(usuario);

            await _contexto.SaveChangesAsync();
            return Ok();
        }
    }
}
