using CrudBaseDatos.Data;
using CrudBaseDatos.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudBaseDatos
{
    public class AutoRepository : IAutoRepository
    {
        private readonly AppDbContext _context;
        public AutoRepository(AppDbContext context) => _context = context;

        public async Task<List<Auto>> ObtenerTodos() =>
            await _context.Autos.Include(x => x.Categoria).ToListAsync();

        public async Task<Auto?> ObtenerPorId(int id) =>
            await _context.Autos.Include(x => x.Categoria).FirstOrDefaultAsync(x => x.Id == id);

        public async Task Agregar(Auto auto) => await _context.Autos.AddAsync(auto);

        public void Actualizar(Auto auto) => _context.Autos.Update(auto);

        public void Eliminar(Auto auto) => _context.Autos.Remove(auto);

        public async Task<bool> Guardar()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }

}
