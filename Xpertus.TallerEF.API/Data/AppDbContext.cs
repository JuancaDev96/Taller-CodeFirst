using Microsoft.EntityFrameworkCore;
using Xpertus.TallerEF.API.Entities;

namespace Xpertus.TallerEF.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Alumno> Alumnos { get; set; } = default!;
        public DbSet<Curso> Cursos { get; set; } = default!;
        public DbSet<Nota> Notas { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
