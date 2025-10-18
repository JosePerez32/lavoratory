namespace NelsonLabs.Models
{
    public class TipoAnalisis
    {
        public int Id { get; set; }
        public string ?Nombre { get; set; }
        public string? Descripcion { get; set; }
        public decimal? Precio { get; set; }
        public int TiempoResultadoHoras { get; set; }

        // Navigation property - Un tipo de análisis tiene MUCHAS muestras
        public List<Muestra> Muestras { get; set; } = new();
    }
}