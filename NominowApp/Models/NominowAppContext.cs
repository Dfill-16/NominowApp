using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace NominowApp.Models
{
    public class NominowAppContext : DbContext
    {
        public NominowAppContext() : base("DefaultConnection")
        {

        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            // Relación: Empleado → ProgramacionJornada
            modelBuilder.Entity<ProgramacionJornada>()
                .HasRequired(p => p.Empleado)
                .WithMany(e => e.ProgramacionJornadas)
                .HasForeignKey(p => p.Empleado_id);


            // Relación: Turno → ProgramacionJornada
            modelBuilder.Entity<ProgramacionJornada>()
                .HasRequired(p => p.Turno)
                .WithMany(t => t.ProgramacionJornadas)
                .HasForeignKey(p => p.Turno_id);

            // CambioTurno → ProgramacionJornadaOrigen
            modelBuilder.Entity<CambioTurno>()
                .HasRequired(c => c.ProgramacionJornadaOrigen)
                .WithMany(p => p.CambioTurnosOrigen)
                .HasForeignKey(c => c.ProgramacionJornadaOrigen_id);

            // Relación: CambioTurno → ProgramacionJornadaDestino
            modelBuilder.Entity<CambioTurno>()
                .HasRequired(c => c.ProgramacionJornadaDestino)
                .WithMany(p => p.CambioTurnosDestino)
                .HasForeignKey(c => c.ProgramacionJornadaDestino_id);

            // Relación: CambioTurno → Empleado (anterior)
            modelBuilder.Entity<CambioTurno>()
                .HasRequired(c => c.EmpleadoAnterior)
                .WithMany(e => e.CambioTurnosOrigen)
                .HasForeignKey(c => c.EmpleadoAnterior_id);

            // Relación: CambioTurno → Empleado (nuevo)
            modelBuilder.Entity<CambioTurno>()
                .HasRequired(c => c.EmpleadoCambio)
                .WithMany(e => e.CambioTurnosDestino)
                .HasForeignKey(c => c.EmpleadoCambio_id);

            // Relación: Jornada → PagoTurno
            modelBuilder.Entity<PagoTurno>()
            .HasRequired(p => p.Jornada)
            .WithOptional(j => j.PagoTurno);

            modelBuilder.Entity<Empleado>()
            .HasOptional(e => e.Usuario)
            .WithRequired(u => u.Empleado);

            modelBuilder.Entity<Empleado>()
            .Property(e => e.Usuario_id)
            .HasColumnName("Usuario_id");


            modelBuilder.Entity<Empleado>()
            .Property(e => e.Correo)
            .HasColumnName("Correo");

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<ProgramacionJornada> ProgramacionesJornada { get; set; }
        public DbSet<CambioTurno> CambiosTurno { get; set; }
        public DbSet<Jornada> Jornadas { get; set; }
        public DbSet<PagoTurno> PagoTurno { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}