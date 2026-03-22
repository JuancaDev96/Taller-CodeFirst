namespace Xpertus.TallerEF.API.Entities
{
    public class Nota
    {
        public int Id { get; set; }
        public int AlumnoId { get; set; }
        public int CursoId { get; set; }
        public decimal Valor { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        public Alumno? Alumno { get; set; }
        public Curso? Curso { get; set; }
    }
}
