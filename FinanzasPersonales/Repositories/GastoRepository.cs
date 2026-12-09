using FinanzasPersonales.Data;
using FinanzasPersonales.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanzasPersonales.Repositories
{
    // REPOSITORIO de gastos: acceso a datos de la tabla Gastos
    public class GastoRepository : IGastoRepository
    {
        private readonly AppDbContext _context;

        public GastoRepository(AppDbContext context)
        {
            _context = context;
        }

        // Si viene categoriaId, filtra por esa categoría. Si es null, trae todos.
        public async Task<List<Gasto>> ObtenerTodosAsync(int? categoriaId = null)
        {
            var consulta = _context.Gastos
                .Include(g => g.Categoria)   // JOIN con Categorias para tener el nombre
                .AsQueryable();

            if (categoriaId.HasValue)
            {
                consulta = consulta.Where(g => g.CategoriaId == categoriaId.Value);
            }

            return await consulta
                .OrderByDescending(g => g.Fecha)   // los más nuevos primero
                .ThenByDescending(g => g.Id)
                .ToListAsync();
        }

        public async Task<Gasto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Gastos
                .Include(g => g.Categoria)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task AgregarAsync(Gasto gasto)
        {
            _context.Gastos.Add(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Gasto gasto)
        {
            _context.Gastos.Update(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Gasto gasto)
        {
            _context.Gastos.Remove(gasto);
            await _context.SaveChangesAsync();
        }
    }
}
