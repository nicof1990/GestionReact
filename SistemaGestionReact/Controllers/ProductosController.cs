using Microsoft.AspNetCore.Mvc;
using SistemaGestionReact.Context;
using SistemaGestionReact.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionReact.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : Controller
    {
        private readonly GestionContext _context;
        public ProductosController(GestionContext context)
        {
            _context = context;
        } 

        [HttpGet]
        public async Task<ActionResult<ICollection<Producto>>> Get()
        {
            return await _context.Productos.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Producto>> Post(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return Ok(producto);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> Get(Guid id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return Ok(producto);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Producto>> Put(Guid id, Producto producto)
        {
            var existingProducto = await _context.Productos.FindAsync(id);
            if (existingProducto == null)
            {
                return NotFound();
            }

            existingProducto.Nombre = producto.Nombre;
            existingProducto.Precio = producto.Precio;
            existingProducto.Activo = producto.Activo;

            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
