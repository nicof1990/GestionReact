namespace SistemaGestionReact.Models
{
    public class Cliente
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public ICollection<DetallePedido> DetallesPedidos { get; set; } = new List<DetallePedido>();
    }
}
