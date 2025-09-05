using GestionCitasMedicas.Models;
using GestionCitasMedicas.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionCitasMedicas.Data
{
    public class AplicacionDbContext : DbContext
    {
        public AplicacionDbContext(DbContextOptions<AplicacionDbContext> options) : base(options)
        {

        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Historial> Historiales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Cita-Medico
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Medico)
                .WithMany(m => m.Citas)
                .HasForeignKey(c => c.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Historial-Paciente
            modelBuilder.Entity<Historial>()
                .HasOne(h => h.Paciente)
                .WithMany(p => p.Historiales)
                .HasForeignKey(h => h.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Historial-Medico
            modelBuilder.Entity<Historial>()
                .HasOne(h => h.Medico)
                .WithMany(m => m.Historiales)
                .HasForeignKey(h => h.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Usuario-Paciente (1:1)
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Paciente)
                .WithOne(p => p.Usuario)
                .HasForeignKey<Paciente>(p => p.UsuarioId);

            // Relación Usuario-Medico (1:1)
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Medico)
                .WithOne(m => m.Usuario)
                .HasForeignKey<Medico>(m => m.UsuarioId);
        }
    }
}