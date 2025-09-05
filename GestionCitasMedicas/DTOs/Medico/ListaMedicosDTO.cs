namespace GestionCitasMedicas.Server.DTOs.Medico
{
    public class ListaMedicosDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Especialidad { get; set; }
        public string? Email { get; set; }
        public string Telefono { get; set; }
    }
}
