using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using GestionCitasMedicas.Client.Models.Auth;
using GestionCitasMedicas.Client.Models.Pacientes;

namespace GestionCitasMedicas.Client.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5206/api/");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            var response = await _httpClient.PostAsJsonAsync("Auth/login", model);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Mensaje = "Credenciales incorrectas";
                return View(model);
            }

            var result = JsonConvert.DeserializeObject<LoginResponse>(
                await response.Content.ReadAsStringAsync()
            );

            switch (result.Rol)
            {
                case "Admin":
                    return RedirectToAction("Panel", "Admin");
                case "Medico":
                    if (result.MedicoId.HasValue)
                        HttpContext.Session.SetString("MedicoId", result.MedicoId.Value.ToString());
                    return RedirectToAction("Panel", "Medico");
                case "Paciente":
                    if (result.PacienteId.HasValue && result.PacienteId.Value != 0)
                        HttpContext.Session.SetString("PacienteId", result.PacienteId.Value.ToString());
                    else
                        ViewBag.Mensaje = "No se encontró información de paciente asociada a este usuario";
                    return RedirectToAction("Panel", "Paciente");
            }

            ViewBag.Mensaje = "Credenciales incorrectas.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(CrearPacientes crearPaciente)
        {
            if (!ModelState.IsValid)
                return View(crearPaciente);

            var response = await _httpClient.PostAsJsonAsync("Paciente/CrearPaciente", crearPaciente);

            if (response.IsSuccessStatusCode)
            {
                TempData["RegistroExitoso"] = "Registro exitoso. Inicia sesión para continuar.";
                return RedirectToAction("Login");
            }

            // Leer el contenido del error que envía la API
            var errorContent = await response.Content.ReadAsStringAsync();
            try
            {
                var errorObj = JsonConvert.DeserializeObject<Dictionary<string, string>>(errorContent);
                if (errorObj != null && errorObj.ContainsKey("error"))
                    ViewBag.Mensaje = errorObj["error"];
                else
                    ViewBag.Mensaje = "Error al registrar el paciente.";
            }
            catch
            {
                ViewBag.Mensaje = "Error inesperado al registrar el paciente.";
            }

            return View(crearPaciente);
        }

    }
}