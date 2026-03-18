using CrudBaseDatos.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudBaseDatos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Auto> Autos => Set<Auto>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
    }
}
