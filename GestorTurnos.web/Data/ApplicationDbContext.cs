using GestorTurnos.web.Data.Entities;
using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;

namespace GestorTurnos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Afiliado> Afiliados { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Caja> Cajas { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<HistorialAtencion> HistorialAtencions { get; set; } 
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Caja>()
                .HasOne(c => c.FuncionarioAsignado)
                .WithOne(f => f.CajaAsignada)
                .HasForeignKey<Funcionario>(f => f.CajaId); // Asegúrate de que esto sea correcto
        }

    }
    
    
}

    
