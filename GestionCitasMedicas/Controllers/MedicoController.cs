using GestionCitasMedicas.Data;
using GestionCitasMedicas.Models;
using GestionCitasMedicas.Server.DTOs.Medico;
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
            var medico = await _contexto.Medicos.FindAsync(id);
            
            if (medico == null)
            {
                return NotFound();
            }
            return Ok(medico);
        }

        [HttpGet]
        public async Task<IActionResult> GetMedicoConEspecialidad()
        {
            var medicos = await _contexto.Medicos
                .Select(m => new MedicoListaDTO
                {
                    Id = m.Id,
                    NombreConEspecialidad = m.Nombre + " (" + m.Especialidad + ")"
                })
                .ToListAsync();

            return Ok(medicos);
        }

        [HttpPost]
        public async Task<IActionResult> AddMedico(MedicoDTO medicoDTO)
        {
            if (!ModelState.IsValid)
            return BadRequest(ModelState);

            var medico = new Medico()
            {
                Nombre = medicoDTO.Nombre,
                Especialidad = medicoDTO.Especialidad,
                CorreoElectronico = medicoDTO.CorreoElectronico,
                Telefono = medicoDTO.Telefono,
            };

            _contexto.Medicos.Add(medico);
            await _contexto.SaveChangesAsync();

            return Ok(medico);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMedico(int id, UpdateMedicoDTO updateMedicoDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var medico = await _contexto.Medicos.FindAsync(id);

            if(medico == null)
            {
                return NotFound();
            }
            
            medico.Nombre = updateMedicoDTO.Nombre;
            medico.CorreoElectronico = updateMedicoDTO.CorreoElectronico;
            medico.Telefono = updateMedicoDTO.Telefono;
            
            _contexto.Medicos.Update(medico);
            await _contexto.SaveChangesAsync();

            return Ok(medico);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMedico(int id)
        {
            var medico = await _contexto.Medicos.FindAsync(id);

            if(medico == null)
            {
                return NotFound();
            }

            _contexto.Medicos.Remove(medico);
            await _contexto.SaveChangesAsync();

            return Ok();
        }
    }
}