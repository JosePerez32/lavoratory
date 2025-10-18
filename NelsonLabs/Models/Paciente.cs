namespace NelsonLabs.Models
{
    public class Paciente
    {
        public int Id { get; set; }
        public string ?Nombre { get; set; }
        public string ?Email { get; set; }
        public string ?Telefono { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navigation property - Un paciente tiene MUCHAS muestras
        public List<Muestra> Muestras { get; set; } = new();
    }
}

