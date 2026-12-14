using Microsoft.AspNetCore.Mvc;
using SistemaGestionReact.Context;
using SistemaGestionReact.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionReact.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : Controller
    {
        private readonly GestionContext _context;

        public ClientesController(GestionContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<Cliente>>> Get()
        {
            return await _context.Clientes.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Cliente>> Post(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return Ok(cliente);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> Get(Guid id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Cliente>> Put(Guid id, Cliente cliente)
        {
            var existingCliente = await _context.Clientes.FindAsync(id);

            if (existingCliente == null)
            {
                return NotFound();
            }

            existingCliente.Nombre = cliente.Nombre;
            existingCliente.Telefono = cliente.Telefono;
            existingCliente.Email = cliente.Email;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
