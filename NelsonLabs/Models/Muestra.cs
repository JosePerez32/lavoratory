namespace NelsonLabs.Models
{
    public class Muestra
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int TipoAnalisisId { get; set; }
        public DateTime FechaToma { get; set; } = DateTime.Now;
        public string Estado { get; set; } = "Pendiente";
        public string ?Resultado { get; set; }
        public DateTime? FechaResultado { get; set; }

        // Navigation properties
        public Paciente ?Paciente { get; set; }
        public TipoAnalisis ?TipoAnalisis { get; set; }
    }
}