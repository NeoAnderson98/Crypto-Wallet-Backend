namespace CryptoWalletApi.Models
{
    public class CryptoTransaction
    {
        public int Id { get; set; }
        public string CryptoCode { get; set; } = string.Empty;
        public decimal CryptoAmount { get; set; }
        public decimal Money { get; set; }
        public string Action { get; set; } = string.Empty; // "compra o venta"
        public DateTime DateTime { get; set; }

        public int ClientId { get; set; }
    }
}
