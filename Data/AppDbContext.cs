using CryptoWalletApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace CryptoWalletApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<CryptoTransaction> Transactions { get; set; }
        public DbSet<Client> Clients { get; set; }

    }
}
