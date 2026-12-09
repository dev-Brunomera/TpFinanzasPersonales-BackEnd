using FinanzasPersonales.DTOs;

namespace FinanzasPersonales.Services
{
    // INTERFAZ del servicio de categorías.
    // Fijate que trabaja con DTOs, nunca con entidades: el Controller no conoce la base de datos.
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ObtenerTodasAsync();
        Task<CategoriaDto?> ObtenerPorIdAsync(int id);
        Task<Resultado> CrearAsync(CategoriaDto dto);
        Task<Resultado> EditarAsync(CategoriaDto dto);
        Task<Resultado> EliminarAsync(int id);
    }
}
