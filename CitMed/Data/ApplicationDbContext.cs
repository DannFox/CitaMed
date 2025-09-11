using CitMed.Models;
using Microsoft.EntityFrameworkCore;

namespace CitMed.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // ✅ CORRECTO - Solo Microsoft.EntityFrameworkCore
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Credencial> Credenciales { get; set; }
        public DbSet<TokenRecuperacion> TokensRecuperacion { get; set; }

        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<HistorialMedico> HistorialesMedicos { get; set; }
        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Paciente>()
                .HasOne(p => p.HistorialMedico)
                .WithOne(h => h.Paciente)
                .HasForeignKey<HistorialMedico>(h => h.id_paciente);

            modelBuilder.Entity<Empleado>()
                .HasOne(e => e.Credencial)
                .WithOne(c => c.Empleado)
                .HasForeignKey<Credencial>(c => c.IdEmpleado);

            modelBuilder.Entity<Empleado>()
                .HasOne(e => e.Especialidad)
                .WithMany(es => es.Empleados)
                .HasForeignKey(e => e.EspecialidadId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany()
                .HasForeignKey(c => c.id_paciente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Empleado)
                .WithMany()
                .HasForeignKey(c => c.id_empleado)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
