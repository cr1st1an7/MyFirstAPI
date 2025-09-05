using GestionCitasMedicas.Data;
using GestionCitasMedicas.Server.DTOs.UsuariosAdmin;
using GestionCitasMedicas.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GestionCitasMedicas.Server.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class AdminController : Controller
    {
        private readonly AplicacionDbContext _contexto;
        public AdminController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUsuarioById(int id)
        {
            var usuario = await _contexto.Usuarios
                .Where(u => u.Id == id)
                .Select(u => new CrearUsuariosDTO
                {
                    Id = u.Id,
                    NombreUsuario = u.NombreUsuario,
                    Nombre = u.Nombre,
                    Email = u.Email,
                    Rol = u.Rol,
                    Contraseña = u.Contraseña
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound();

            return Ok(usuario); 
        }

        [HttpGet("Usuarios")]
        public async Task<IActionResult> GetAllUsuarios()
        {
            var usuarios = await _contexto.Usuarios
                .Select(u => new ListaUsuariosDTO
                {
                    Id = u.Id,
                    NombreUsuario = u.NombreUsuario,
                    Nombre = u.Nombre,
                    Email = u.Email,
                    Rol = u.Rol
                })
                .ToListAsync();

            return Ok(usuarios);
        }


        [HttpPost("CrearUsuario")]
        public async Task<IActionResult> CreateUsuario(CrearUsuariosDTO crearUsuarios)
        {
            if (await _contexto.Usuarios.AnyAsync(u => u.Email == crearUsuarios.Email))
                return BadRequest("El email ya está registrado.");

            if (await _contexto.Usuarios.AnyAsync(u => u.NombreUsuario == crearUsuarios.NombreUsuario))
                return BadRequest("El nombre de usuario ya existe.");

            var usuario = new Usuario
            {
                NombreUsuario = crearUsuarios.NombreUsuario,
                Nombre = crearUsuarios.Nombre,
                Email = crearUsuarios.Email,
                Rol = crearUsuarios.Rol,
                Contraseña = crearUsuarios.Contraseña
            };

            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();

            return Ok(usuario);
        }

        [HttpPut("ActualizarUsuario/{id:int}")]
        public async Task<IActionResult> UpdateUsuario(int id, CrearUsuariosDTO usuarioActualizado)
        {
            var usuario = await _contexto.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            if (await _contexto.Usuarios.AnyAsync(u => u.Email == usuarioActualizado.Email && u.Id != id))
                return BadRequest("El email ya está registrado.");

            if (await _contexto.Usuarios.AnyAsync(u => u.NombreUsuario == usuarioActualizado.NombreUsuario && u.Id != id))
                return BadRequest("El nombre de usuario ya existe.");

            usuario.NombreUsuario = usuarioActualizado.NombreUsuario;
            usuario.Nombre = usuarioActualizado.Nombre;
            usuario.Email = usuarioActualizado.Email;
            usuario.Rol = usuarioActualizado.Rol;
            usuario.Contraseña = usuarioActualizado.Contraseña;

            _contexto.Usuarios.Update(usuario);
            await _contexto.SaveChangesAsync();

            return Ok(usuario);
        }

        [HttpDelete("EliminarUsuario/{id:int}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _contexto.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Usuario no encontrado");

            // Verificar si el usuario es médico
            var medicoRelacionado = await _contexto.Medicos
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.UsuarioId == id);

            if (medicoRelacionado != null)
            {
                // Eliminar historiales y citas del médico
                var historiales = _contexto.Historiales.Where(h => h.MedicoId == medicoRelacionado.Id);
                _contexto.Historiales.RemoveRange(historiales);

                var citas = _contexto.Citas.Where(c => c.MedicoId == medicoRelacionado.Id);
                _contexto.Citas.RemoveRange(citas);

                _contexto.Medicos.Remove(medicoRelacionado);
            }

            // Verificar si el usuario es paciente
            var pacienteRelacionado = await _contexto.Pacientes
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.UsuarioId == id);

            if (pacienteRelacionado != null)
            {
                // Eliminar historiales del paciente
                var historialesPaciente = _contexto.Historiales.Where(h => h.PacienteId == pacienteRelacionado.Id);
                _contexto.Historiales.RemoveRange(historialesPaciente);

                // Eliminar citas del paciente
                var citasPaciente = _contexto.Citas.Where(c => c.PacienteId == pacienteRelacionado.Id);
                _contexto.Citas.RemoveRange(citasPaciente);

                _contexto.Pacientes.Remove(pacienteRelacionado);
            }

            // Finalmente eliminar el usuario
            _contexto.Usuarios.Remove(usuario);

            await _contexto.SaveChangesAsync();

            return Ok("Usuario eliminado correctamente");
        }
    }
}
