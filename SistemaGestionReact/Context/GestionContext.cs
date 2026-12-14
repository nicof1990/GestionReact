using Microsoft.EntityFrameworkCore;
using SistemaGestionReact.Models;

namespace SistemaGestionReact.Context
{
    public class GestionContext: DbContext
    {
        public GestionContext(DbContextOptions<GestionContext> options)
            : base(options)
        {
        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedidos { get; set; }
        public DbSet<MovimientoCuentaCorriente> MovimientosCuentaCorriente { get; set; }

    }
}
