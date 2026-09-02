using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CryptoWalletApi.Data;
using CryptoWalletApi.Models;

namespace CryptoWalletApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /clients - Obtiene todos los clientes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _context.Clients.ToListAsync();
            return Ok(clients);
        }

        // POST /clients - Crea un nuevo cliente
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClientRequest request)
        {
            if (string.IsNullOrEmpty(request.Name))
                return BadRequest("El nombre no puede estar vacío.");

            if (string.IsNullOrEmpty(request.Email) || !request.Email.Contains("@"))
                return BadRequest("El email no es válido.");

            var client = new Client
            {
                Name = request.Name,
                Email = request.Email
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return Ok(client);
        }

        // GET /clients/{id} - Obtiene un cliente por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound("Cliente no encontrado.");
            return Ok(client);
        }

        // PATCH /clients/{id} - Edita un cliente
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClientRequest request)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound("Cliente no encontrado.");

            if (!string.IsNullOrEmpty(request.Name))
                client.Name = request.Name;

            if (!string.IsNullOrEmpty(request.Email))
                client.Email = request.Email;

            await _context.SaveChangesAsync();
            return Ok(client);
        }

        // DELETE /clients/{id} - Borra un cliente
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound("Cliente no encontrado.");

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return Ok("Cliente eliminado.");
        }
    }

    public class ClientRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

}
