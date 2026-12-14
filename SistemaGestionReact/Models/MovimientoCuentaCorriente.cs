namespace SistemaGestionReact.Models
{
    public class MovimientoCuentaCorriente
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public string Concepto { get; set; }    
        public decimal Importe { get; set; }
    }
}
