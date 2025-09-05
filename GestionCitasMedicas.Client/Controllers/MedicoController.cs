using GestionCitasMedicas.Client.Models.Citas;
using GestionCitasMedicas.Client.Models.Historial;
using GestionCitasMedicas.Client.Models.Pacientes;
using GestionCitasMedicas.Client.Models.Medicos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace GestionCitasMedicas.Client.Controllers
{
    public class MedicoController : Controller
    {
        private readonly HttpClient _httpClient;

        public MedicoController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5206/api/");
        }

        public IActionResult Panel()
        {
            return View();
        }

        public async Task<IActionResult> CitasMedico()
        {
            int medicoId = Convert.ToInt32(HttpContext.Session.GetString("MedicoId"));

            var response = await _httpClient.GetAsync($"Cita/Medico/{medicoId}");
            if (!response.IsSuccessStatusCode)
            {
                return PartialView("_CitaMedicos", new List<Cita>());
            }

            var citas = await response.Content.ReadFromJsonAsync<IEnumerable<Cita>>();

            return PartialView("_CitaMedicos", citas);
        }


        public async Task<IActionResult> HistorialMedico()
        {
            var historiales = await _httpClient.GetFromJsonAsync<List<Historial>>("Historial/Listar")
                              ?? new List<Historial>();

            return PartialView("_HistorialMedico", historiales);
        }

        [HttpGet]
        public async Task<IActionResult> RegistrarHistorial()
        {
            var response = await _httpClient.GetAsync("Paciente/Listar");
            var pacientesList = new List<SelectListItem>();

            if (response.IsSuccessStatusCode)
            {
                var pacientes = await response.Content.ReadFromJsonAsync<List<PacienteSelect>>();
                pacientesList = pacientes.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.NombreCompleto
                }).ToList();
            }

            ViewBag.Pacientes = pacientesList;
            return PartialView("_RegistrarHistorialMedico", new RegistrarHistorial());
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarHistorial(RegistrarHistorial registrar)
        {
            // Asignar el MedicoId desde la sesión
            registrar.MedicoId = Convert.ToInt32(HttpContext.Session.GetString("MedicoId"));

            var json = JsonConvert.SerializeObject(registrar);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Historial/Registrar", content);

            if (!response.IsSuccessStatusCode)
                return BadRequest(await response.Content.ReadAsStringAsync());

            // Se devuelve la lista de historiales actualizada
            var historiales = await _httpClient.GetFromJsonAsync<List<Historial>>("Historial/Listar")
                              ?? new List<Historial>();

            return PartialView("_HistorialMedico", historiales);
        }

        [HttpGet]
        public async Task<IActionResult> PerfilMedico()
        {
            int medicoId = Convert.ToInt32(HttpContext.Session.GetString("MedicoId"));
            var medico = await _httpClient.GetFromJsonAsync<ActualizarPerfilMedico>($"Medico/{medicoId}");

            ViewBag.Mensaje = TempData["Mensaje"];

            if (medico == null)
                return PartialView("_PerfilMedico", new ActualizarPerfilMedico());

            return PartialView("_PerfilMedico", medico);
        }


        [HttpPost]
        public async Task<IActionResult> ActualizarPerfil(ActualizarPerfilMedico medico)
        {
            var response = await _httpClient.PutAsJsonAsync($"Medico/ActualizarPerfil/{medico.Id}", medico);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "✅ Perfil actualizado correctamente.";
                return Json(new { success = true });
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Mensaje"] = "Error: " + error;
                return PartialView("_PerfilMedico", medico);
            }
        }
    }
}
