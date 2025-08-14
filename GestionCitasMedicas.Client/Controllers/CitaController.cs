using GestionCitasMedicas.Client.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Client.Controllers
{
    public class CitaController : Controller
    {
        private readonly HttpClient _httpClient;
        public CitaController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5206");
        }

        public async Task<IActionResult> Indice()
        {
            var response = await _httpClient.GetAsync("api/Cita");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                
                var cita = JsonSerializer.Deserialize<IEnumerable<CitaListClient>>(content);

                return View("indice", cita);
            }
            return View(new List<CitaListClient>());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var responseMedicos = await _httpClient.GetAsync("api/Medico");
            if (responseMedicos.IsSuccessStatusCode)
            {
                var jsonMedicos = await responseMedicos.Content.ReadAsStringAsync();
                var medicos = JsonSerializer.Deserialize<List<MedicoClient>>(jsonMedicos);

                ViewBag.Medicos = new SelectList(medicos, "Id", "NombreConEspecialidad");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CitaCreateClient nuevaCita)
        {
            if (ModelState.IsValid)
            {
                var json = JsonSerializer.Serialize(nuevaCita);

                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/Cita", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Indice");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al crear la cita");
                }
            }

            var responseMedicos = await _httpClient.GetAsync("api/Medico");
            if (responseMedicos.IsSuccessStatusCode)
            {
                var jsonMedicos = await responseMedicos.Content.ReadAsStringAsync();
                var medicos = JsonSerializer.Deserialize<List<MedicoClient>>(jsonMedicos);

                ViewBag.Medicos = new SelectList(medicos, "Id", "NombreConEspecialidad");
            }

            return View(nuevaCita);
        }
    }
}
