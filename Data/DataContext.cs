using Microsoft.EntityFrameworkCore;

namespace InmobiliariaApp.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) {}

        public DbSet<Models.Propietario> Propietarios { get; set; }
        public DbSet<Models.Inquilino> Inquilinos { get; set; }
    }
}
