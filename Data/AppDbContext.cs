using Microsoft.EntityFrameworkCore;
using ControleGasto.Models;

namespace ControleGasto.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Gasto> Gastos { get; set; }

    }
}
