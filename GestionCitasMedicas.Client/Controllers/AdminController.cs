using GestionCitasMedicas.Client.Models.Usuarios;
using GestionCitasMedicas.Client.Models.Medicos;
using GestionCitasMedicas.Client.Models.Pacientes;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace GestionCitasMedicas.Client.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5206/api/");
        }

        public IActionResult Panel()
        {
            return View();
        }

        //USUARIOS
        public async Task<IActionResult> UsuariosParcial()
        {
            var response = await _httpClient.GetAsync("Admin/Usuarios");
            if (!response.IsSuccessStatusCode)
                return PartialView("_Usuarios", new List<ListaUsuarios>());

            var json = await response.Content.ReadAsStringAsync();
            var usuarios = JsonConvert.DeserializeObject<List<ListaUsuarios>>(json);

            return PartialView("_Usuarios", usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> CrearEditarUsuario(int id = 0)
        {
            CrearUsuarios usuario = new CrearUsuarios();

            if (id != 0)
            {
                var response = await _httpClient.GetAsync($"Admin/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    usuario = JsonConvert.DeserializeObject<CrearUsuarios>(json);
                }
            }
            return PartialView("_CrearActualizarUsuario", usuario);
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario(CrearUsuarios usuario)
        {
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Admin/CrearUsuario", content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }

            return await UsuariosParcial();
        }

        [HttpPost]
        public async Task<IActionResult> EditarUsuario(CrearUsuarios usuario)
        {
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Admin/ActualizarUsuario/{usuario.Id}", content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }

            return await UsuariosParcial();
        }

        [HttpGet]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var response = await _httpClient.DeleteAsync($"Admin/EliminarUsuario/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }

            return await UsuariosParcial();
        }


        //MEDICOS
        public async Task<IActionResult> MedicosParcial()
        {
            var response = await _httpClient.GetAsync("Medico");
            if (!response.IsSuccessStatusCode)
                return PartialView("_Medicos", new List<ListaMedicos>());

            var json = await response.Content.ReadAsStringAsync();
            var medicos = JsonConvert.DeserializeObject<List<ListaMedicos>>(json);

            return PartialView("_Medicos", medicos);
        }

        [HttpGet]
        public async Task<IActionResult> CrearEditarMedico(int id = 0)
        {
            CrearMedicos medico = new CrearMedicos();

            if (id != 0)
            {
                var response = await _httpClient.GetAsync($"Medico/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    medico = JsonConvert.DeserializeObject<CrearMedicos>(json);
                }
            }
            return PartialView("_CrearActualizarMedico", medico);
        }

        [HttpPost]
        public async Task<IActionResult> CrearMedico(CrearMedicos medico)
        {
            var json = JsonConvert.SerializeObject(medico);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Medico/CrearMedico", content);

            if (!response.IsSuccessStatusCode)
                return BadRequest(await response.Content.ReadAsStringAsync());

            return await MedicosParcial();
        }

        [HttpPost]
        public async Task<IActionResult> EditarMedico(CrearMedicos medico)
        {
            var json = JsonConvert.SerializeObject(medico);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Medico/ActualizarMedico/{medico.Id}", content);
            if (!response.IsSuccessStatusCode)
                return BadRequest(await response.Content.ReadAsStringAsync());

            return await MedicosParcial();
        }

        [HttpGet]
        public async Task<IActionResult> EliminarMedico(int id)
        {
            var response = await _httpClient.DeleteAsync($"Medico/EliminarMedico/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }

            return await MedicosParcial();
        }


        //PACIENTES
        public async Task<IActionResult> PacientesParcial()
        {
            var response = await _httpClient.GetAsync("Paciente");
            if (!response.IsSuccessStatusCode)
                return PartialView("_Pacientes", new List<ListaPacientes>());

            var json = await response.Content.ReadAsStringAsync();
            var pacientes = JsonConvert.DeserializeObject<List<ListaPacientes>>(json);

            return PartialView("_Pacientes", pacientes);
        }

        [HttpGet]
        public async Task<IActionResult> EditarPaciente(int id)
        {
            var resp = await _httpClient.GetAsync($"Paciente/{id}");
            if (!resp.IsSuccessStatusCode)
            {
                var error = await resp.Content.ReadAsStringAsync();
                return Content($"Error al obtener paciente desde API: {error}");
            }

            var json = await resp.Content.ReadAsStringAsync();
            var paciente = JsonConvert.DeserializeObject<EditarPacientes>(json);

            return PartialView("_ActualizarPaciente", paciente);
        }


        [HttpPost]
        public async Task<IActionResult> EditarPaciente(EditarPacientes paciente)
        {
            var json = JsonConvert.SerializeObject(paciente);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Paciente/ActualizarPaciente/{paciente.Id}", content);
            if (!response.IsSuccessStatusCode)
                return BadRequest(await response.Content.ReadAsStringAsync());

            return await PacientesParcial();
        }

        [HttpGet]
        public async Task<IActionResult> EliminarPaciente(int id)
        {
            var response = await _httpClient.DeleteAsync($"Paciente/EliminarPaciente/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return BadRequest(error);
            }

            return await PacientesParcial();
        }
    }
}