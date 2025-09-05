using GestionCitasMedicas.Data;
using GestionCitasMedicas.Server.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace GestionCitasMedicas.Server.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly AplicacionDbContext _contexto;
        public AuthController(AplicacionDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _contexto.Usuarios.FirstOrDefault(u => u.NombreUsuario == request.Usuario
                                                            && u.Contraseña == request.Contraseña);

            if (user == null)
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            var response = new LoginResponse
            {
                Usuario = user.NombreUsuario,
                Nombre = user.Nombre,
                Email = user.Email,
                Rol = user.Rol,
                MedicoId = user.Rol == "Medico"
                    ? _contexto.Medicos.FirstOrDefault(m => m.UsuarioId == user.Id)?.Id
                    : null,
                PacienteId = user.Rol == "Paciente"
                    ? _contexto.Pacientes.FirstOrDefault(p => p.UsuarioId == user.Id)?.Id
                    : null
            };

            return Ok(response);
        }
    }
}