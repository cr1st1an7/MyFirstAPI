namespace GestionCitasMedicas.Client.Models.Citas
{
    public class Cita
    {
        public int Id { get; set; }

        public string Paciente { get; set; }

        public string Fecha { get; set; }   
        public TimeSpan Hora { get; set; } 

        public string Estado { get; set; }
        public string? Observaciones { get; set; }
    }
}
