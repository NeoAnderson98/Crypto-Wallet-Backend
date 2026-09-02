using CryptoWalletApi.Data;
using CryptoWalletApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CryptoWalletApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public TransactionsController(AppDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient();
        }

        // GET /transactions - Obtiene todas las transacciones
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? clientId)
        {
            var query = _context.Transactions.AsQueryable();
            if (clientId.HasValue)
            {
                query = query.Where(x => x.ClientId == clientId);
                //filtramos transacciones por cliente
            }
            var transactions = await query
                .OrderByDescending(t => t.DateTime)
                .ToListAsync();
            return Ok(transactions);
        }

        // POST /transactions - Crea una nueva transacción
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TransactionRequest request)
        {
            if (request.CryptoAmount <= 0)
                return BadRequest("La cantidad de criptomonedas debe ser mayor a 0.");

            if (string.IsNullOrEmpty(request.CryptoCode))
                return BadRequest("Debes seleccionar una criptomoneda.");
            if (request.ClientId <= 0)
                return BadRequest("debe seleccionar un cliente");

            // Consultar precio actual a CriptoYa
            decimal price = 0;
            try
            {
                string url = $"https://criptoya.com/api/satoshitango/{request.CryptoCode}/ars/1";
                var response = await _httpClient.GetFromJsonAsync<CriptoYaResponse>(url);
                price = response?.Ask ?? 0;
            }
            catch
            {
                return StatusCode(500, "No se pudo obtener el precio de la criptomoneda.");
            }

            if (price <= 0)
                return StatusCode(500, "El precio obtenido no es válido.");

            if(request.Action == "sale")
            {
                var compras = await _context.Transactions
                    .Where(t => t.ClientId == request.ClientId && t.CryptoCode == request.CryptoCode.ToLower() && t.Action == "purchase")
                    .SumAsync(t => t.CryptoAmount);
                var ventas = await _context.Transactions
                    .Where(t => t.ClientId == request.ClientId && t.CryptoCode == request.CryptoCode.ToLower() && t.Action == "sale")
                    .SumAsync(t => t.CryptoAmount);
                var disponible = compras - ventas;
                if (request.CryptoAmount > disponible)
                {
                    return BadRequest("No tienes suficientes criptomonedas para vender.");
                }
            }
            var transaction = new CryptoTransaction
            {
                CryptoCode = request.CryptoCode.ToLower(),
                CryptoAmount = request.CryptoAmount,
                Money = price * request.CryptoAmount,
                Action = request.Action,
                DateTime = request.DateTime,
                ClientId = request.ClientId
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(transaction);
        }
        // editamos una transaccion que ya existe
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TransactionUpdateRequest request)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound("Transaccion no encontrada");
            }
            if (request.CryptoAmount <= 0)
            {
                return BadRequest("la cantidad debe ser mayor a 0");
            }
            if (string.IsNullOrEmpty(request.CryptoCode))
            {
                return BadRequest("debes seleccionar una cripto");
            }
            // se modifican los campos de transaccion con los datos que vienen con request
            transaction.CryptoCode = request.CryptoCode.ToLower();
            transaction.CryptoAmount = request.CryptoAmount;
            transaction.Money = request.Money;
            transaction.Action = request.Action;
            transaction.DateTime = request.DateTime;

            await _context.SaveChangesAsync();
            return Ok(transaction);
        }
        // eliminar una transaccion
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if(transaction == null)
                return NotFound("transaccion no encontrada");
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return Ok(transaction);
        }

    }

    // Clase auxiliar para recibir los datos del frontend
    public class TransactionRequest
    {
        public string CryptoCode { get; set; } = string.Empty;
        public decimal CryptoAmount { get; set; }
        public DateTime DateTime { get; set; }
        public int ClientId { get; set; }
        public string Action { get; set; } = string.Empty; // "purchase" o "sale"
    }

    // Clase auxiliar para leer la respuesta de CriptoYa
    public class CriptoYaResponse
    {
        public decimal Ask { get; set; }
        public decimal Bid { get; set; }
    }
    // clase auxiliar
    public class TransactionUpdateRequest
    {
        public string CryptoCode { get; set;} = string.Empty;
        public decimal CryptoAmount { get; set; }
        public decimal Money { get; set; }
        public string Action { get; set;} = string.Empty;
        public DateTime DateTime { get; set; }
    }

}
