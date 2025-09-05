namespace GestionCitasMedicas.Client.Models.Pacientes
{
    public class ListaPacientes
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string? Email { get; set; }
        public string Telefono { get; set; }
    }
}
