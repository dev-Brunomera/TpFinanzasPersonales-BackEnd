using FinanzasPersonales.Models;

namespace FinanzasPersonales.Repositories
{
    
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> ObtenerTodasAsync();
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteNombreAsync(string nombre, int idExcluido = 0);
        Task<bool> ExisteAsync(int id);
        Task AgregarAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarAsync(Categoria categoria);
    }
}
