namespace Prueba.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int VehiculoId { get; set; }
        public string Fecha { get; set; } = string.Empty;
        public string TipoServicio { get; set; } = string.Empty;
        public double Costo { get; set; }
        public string Taller { get; set; } = string.Empty;
    }
}
