namespace Xpertus.TallerEF.API.Entities
{
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string Apellidos { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Dni { get; set; } = default!;

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    }
}
