using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xpertus.TallerEF.API.Entities;

namespace Xpertus.TallerEF.API.Configurations
{
    public class NotaConfiguration : IEntityTypeConfiguration<Nota>
    {
        public void Configure(EntityTypeBuilder<Nota> builder)
        {
            builder.ToTable("Notas");

            builder.HasKey(x => x.Id);

            builder.Property(p => p.Valor)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            builder.Property(p => p.Fecha)
               .IsRequired();

            builder.HasOne(a => a.Alumno)
                .WithMany(n => n.Notas)
                .HasForeignKey(n => n.AlumnoId);

            builder.HasOne(a => a.Curso)
               .WithMany(n => n.Notas)
               .HasForeignKey(n => n.CursoId);
        }
    }
}
