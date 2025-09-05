namespace GestionCitasMedicas.Server.DTOs.Historial
{
    public class RegistrarHistorialDTO
    {
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
    }
}
