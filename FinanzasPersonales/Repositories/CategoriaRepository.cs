using FinanzasPersonales.Data;
using FinanzasPersonales.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanzasPersonales.Repositories
{

    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        
        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> ObtenerTodasAsync()
        {
            return await _context.Categorias
                .Include(c => c.Gastos)          
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias
                .Include(c => c.Gastos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        
        public async Task<bool> ExisteNombreAsync(string nombre, int idExcluido = 0)
        {
            return await _context.Categorias
                .AnyAsync(c => c.Nombre == nombre && c.Id != idExcluido);
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _context.Categorias.AnyAsync(c => c.Id == id);
        }

        public async Task AgregarAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();   // recién acá se ejecuta el INSERT
        }

        public async Task ActualizarAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();   // UPDATE
        }

        public async Task EliminarAsync(Categoria categoria)
        {
            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();   // DELETE
        }
    }
}
