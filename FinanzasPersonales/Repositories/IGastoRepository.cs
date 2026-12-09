using FinanzasPersonales.Models;

namespace FinanzasPersonales.Repositories
{
    // INTERFAZ del repositorio de gastos
    public interface IGastoRepository
    {
        Task<List<Gasto>> ObtenerTodosAsync(int? categoriaId = null);
        Task<Gasto?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Gasto gasto);
        Task ActualizarAsync(Gasto gasto);
        Task EliminarAsync(Gasto gasto);
    }
}
