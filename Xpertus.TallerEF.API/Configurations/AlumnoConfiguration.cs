using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xpertus.TallerEF.API.Entities;

namespace Xpertus.TallerEF.API.Configurations
{
    public class AlumnoConfiguration : IEntityTypeConfiguration<Alumno>
    {
        public void Configure(EntityTypeBuilder<Alumno> builder)
        {
            builder.ToTable("Alumnos");

            builder.HasKey(x => x.Id);

            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Apellidos)
               .IsRequired()
               .HasMaxLength(50);

            builder.Property(p => p.Email)
               .IsRequired()
               .HasMaxLength(200);

            builder.Property(p => p.Dni)
              .IsRequired()
              .HasMaxLength(9);

            builder.HasMany(a => a.Notas)
                .WithOne(n => n.Alumno)
                .HasForeignKey(n => n.AlumnoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
