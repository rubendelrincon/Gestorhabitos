using Gestorhabitos.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gestorhabitos.Data
{
    /// <summary>
    /// Contexto de base de datos para la aplicación
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Habito> Habitos { get; set; }
        public DbSet<RegistroCumplimiento> RegistrosCumplimiento { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuración de relaciones
            builder.Entity<Habito>()
                .HasOne(h => h.Usuario)
                .WithMany(u => u.Habitos)
                .HasForeignKey(h => h.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RegistroCumplimiento>()
                .HasOne(r => r.Habito)
                .WithMany(h => h.RegistrosCumplimiento)
                .HasForeignKey(r => r.HabitoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índices para mejorar rendimiento
            builder.Entity<Habito>()
                .HasIndex(h => h.UserId);

            builder.Entity<RegistroCumplimiento>()
                .HasIndex(r => new { r.HabitoId, r.Fecha });
        }
    }
}
