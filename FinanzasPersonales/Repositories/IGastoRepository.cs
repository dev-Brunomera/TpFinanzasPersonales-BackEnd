using FinanzasPersonales.Models;

namespace FinanzasPersonales.Repositories
{
   
    public interface IGastoRepository
    {
        Task<List<Gasto>> ObtenerTodosAsync();
        Task<Gasto?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Gasto gasto);
        Task ActualizarAsync(Gasto gasto);
        Task EliminarAsync(Gasto gasto);
    }
}
