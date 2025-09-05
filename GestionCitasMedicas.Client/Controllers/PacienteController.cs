using GestionCitasMedicas.Client.Models.Citas;
using GestionCitasMedicas.Client.Models.Medicos;
using GestionCitasMedicas.Client.Models.Pacientes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace GestionCitasMedicas.Client.Controllers
{
    public class PacienteController : Controller
    {
        private readonly HttpClient _httpClient;

        public PacienteController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5206/api/");
        }
        public IActionResult Panel()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ReservarCita()
        {
            var response = await _httpClient.GetAsync("Medico/Listar");
            var medicosList = new List<SelectListItem>();

            if (response.IsSuccessStatusCode)
            {
                var medicos = await response.Content.ReadFromJsonAsync<List<MedicoSelect>>();
                medicosList = medicos?.Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.NombreCompleto
                }).ToList() ?? new List<SelectListItem>();
            }

            ViewBag.Medicos = medicosList;
            return PartialView("_ReservarCita");
        }


        [HttpPost]
        public async Task<IActionResult> ReservarCita(RegistrarCita reservarCita)
        {
            // Asignar el PacienteId desde la sesión
            reservarCita.PacienteId = Convert.ToInt32(HttpContext.Session.GetString("PacienteId"));

            var json = JsonConvert.SerializeObject(reservarCita);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Cita/ReservarCita", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ViewBag.Mensaje = "❌ Error: " + error;
                return PartialView("_ReservarCita", reservarCita);
            }

            // Cita creada, ahora obtenemos la lista actualizada de citas
            int pacienteId = reservarCita.PacienteId;
            var citasResponse = await _httpClient.GetAsync($"Cita/Paciente/{pacienteId}");
            var citas = new List<ListaCitas>();

            if (citasResponse.IsSuccessStatusCode)
            {
                citas = await citasResponse.Content.ReadFromJsonAsync<List<ListaCitas>>();
            }

            return PartialView("_MisCitas", citas);
        }

        [HttpGet]
        public async Task<IActionResult> CitasPaciente()
        {
            var pacienteIdStr = HttpContext.Session.GetString("PacienteId");
            if (string.IsNullOrEmpty(pacienteIdStr))
                return PartialView("_MisCitas", new List<ListaCitas>());

            int pacienteId = Convert.ToInt32(pacienteIdStr);

            var response = await _httpClient.GetAsync($"Cita/Paciente/{pacienteId}"); 
            var citas = new List<ListaCitas>();

            if (response.IsSuccessStatusCode)
            {
                citas = await response.Content.ReadFromJsonAsync<List<ListaCitas>>();
            }

            return PartialView("_MisCitas", citas);
        }

        [HttpGet]
        public async Task<IActionResult> PerfilPaciente()
        {
            int pacienteId = Convert.ToInt32(HttpContext.Session.GetString("PacienteId"));
            var paciente = await _httpClient.GetFromJsonAsync<ActualizarPerfilPaciente>($"Paciente/{pacienteId}");

            ViewBag.Mensaje = TempData["Mensaje"];

            if (paciente == null)
                return PartialView("_PerfilPaciente", new ActualizarPerfilPaciente());

            return PartialView("_PerfilPaciente", paciente);
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarPerfil(ActualizarPerfilPaciente paciente)
        {
            var response = await _httpClient.PutAsJsonAsync($"Paciente/ActualizarPerfil/{paciente.Id}", paciente);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "✅ Perfil actualizado correctamente.";
                return Json(new { success = true });
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Mensaje"] = "Error: " + error;
                return PartialView("_PerfilPaciente", paciente);
            }
        }
    }
}
