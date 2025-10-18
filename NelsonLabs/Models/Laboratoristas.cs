namespace NelsonLabs.Models
{
    public class Laboratorista
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Especialidad { get; set; }
        public string? Turno { get; set; } // "Matutino", "Vespertino", "Nocturno"
    }
}