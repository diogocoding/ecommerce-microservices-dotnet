using Microsoft.EntityFrameworkCore;
using SalesService.Models;

namespace SalesService.Data
{
    // Tem que ser 'public' e herdar de ': DbContext'
    public class SalesContext : DbContext
    {
        public SalesContext(DbContextOptions<SalesContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
    }
}