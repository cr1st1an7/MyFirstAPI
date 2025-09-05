namespace GestionCitasMedicas.Client.Models.Historial
{
    public class RegistrarHistorial
    {
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
    }
}
