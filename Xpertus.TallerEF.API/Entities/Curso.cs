namespace Xpertus.TallerEF.API.Entities
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string Descripcion { get; set; } = default!;

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    }
}
