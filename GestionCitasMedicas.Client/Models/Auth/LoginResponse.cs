namespace GestionCitasMedicas.Client.Models.Auth
{
    public class LoginResponse
    {
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }

        public int? MedicoId { get; set; }
        public int? PacienteId { get; set; }
    }
}
