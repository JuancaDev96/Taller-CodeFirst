using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xpertus.TallerEF.API.Entities;

namespace Xpertus.TallerEF.API.Configurations
{
    public class CursoConfiguration : IEntityTypeConfiguration<Curso>
    {
        public void Configure(EntityTypeBuilder<Curso> builder)
        {
            builder.ToTable("Cursos");

            builder.HasKey(x => x.Id);

            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Descripcion)
               .IsRequired()
               .HasMaxLength(200);

            builder.HasMany(a => a.Notas)
                .WithOne(n => n.Curso)
                .HasForeignKey(n => n.CursoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Curso { Id = 1, Nombre = "Matemáticas", Descripcion = "Curso de matemáticas básicas" },
                new Curso { Id = 2, Nombre = "Historia", Descripcion = "Curso de historia mundial" },
                new Curso { Id = 3, Nombre = "Programación", Descripcion = "Curso de introducción a la programación" }
            );
        }
    }
}
