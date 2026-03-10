using Microsoft.EntityFrameworkCore;
using ZapasExamen.Models;
using ZapasExamen.Repositories;

namespace ZapasExamen.Data
{
    public class ZapatillasContext : DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> options)
            : base(options) { }

        public DbSet<Zapatilla> Zapatillas { get; set; }
        public DbSet<ImagenZapatilla> ImagenZapatilla { get; set; }
    }
}
