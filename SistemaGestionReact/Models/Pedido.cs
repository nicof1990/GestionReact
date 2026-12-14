namespace SistemaGestionReact.Models
{
    public class Pedido
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }
        public Guid ClienteID { get; set; }
        public Cliente Cliente { get; set; } = null!;

    }
}
