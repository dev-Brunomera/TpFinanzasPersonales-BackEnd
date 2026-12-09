using FinanzasPersonales.Models;

namespace FinanzasPersonales.Repositories
{
    // INTERFAZ del repositorio: define QUÉ operaciones se pueden hacer con la tabla Categorias,
    // pero no CÓMO. La implementación está en CategoriaRepository.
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
