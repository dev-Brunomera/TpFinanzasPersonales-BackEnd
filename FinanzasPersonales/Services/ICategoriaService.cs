using FinanzasPersonales.DTOs;

namespace FinanzasPersonales.Services
{
 
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ObtenerTodasAsync();
        Task<CategoriaDto?> ObtenerPorIdAsync(int id);
        Task<Resultado> CrearAsync(CategoriaDto dto);
        Task<Resultado> EditarAsync(CategoriaDto dto);
        Task<Resultado> EliminarAsync(int id);
    }
}
