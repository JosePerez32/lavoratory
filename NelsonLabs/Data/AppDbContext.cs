using Microsoft.EntityFrameworkCore;
using NelsonLabs.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace NelsonLabs.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tablas en la base de datos
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Muestra> Muestras { get; set; }
        public DbSet<TipoAnalisis> TiposAnalisis { get; set; }
        public DbSet<Laboratorista>? Laboratoristas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar relaciones
            modelBuilder.Entity<Muestra>()
                .HasOne(m => m.Paciente)
                .WithMany(p => p.Muestras)
                .HasForeignKey(m => m.PacienteId);

            modelBuilder.Entity<Muestra>()
                .HasOne(m => m.TipoAnalisis)
                .WithMany(t => t.Muestras)
                .HasForeignKey(m => m.TipoAnalisisId);
        }
    }
}