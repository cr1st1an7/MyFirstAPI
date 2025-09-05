namespace GestionCitasMedicas.Server.DTOs.Historial
{
    public class HistorialDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string? Diagnostico { get; set; }
        public string? Tratamiento { get; set; }

        public string Paciente { get; set; }
    }
}
