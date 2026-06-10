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
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _context.Transactions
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

            var transaction = new CryptoTransaction
            {
                CryptoCode = request.CryptoCode.ToLower(),
                CryptoAmount = request.CryptoAmount,
                Money = price * request.CryptoAmount,
                Action = "purchase",
                DateTime = request.DateTime
            };

            _context.Transactions.Add(transaction);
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
    }

    // Clase auxiliar para leer la respuesta de CriptoYa
    public class CriptoYaResponse
    {
        public decimal Ask { get; set; }
        public decimal Bid { get; set; }
    }
}
