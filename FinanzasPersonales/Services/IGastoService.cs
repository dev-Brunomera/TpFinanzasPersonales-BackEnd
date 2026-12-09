using FinanzasPersonales.DTOs;

namespace FinanzasPersonales.Services
{
    // INTERFAZ del servicio de gastos
    public interface IGastoService
    {
        Task<List<GastoDto>> ObtenerTodosAsync(int? categoriaId = null);
        Task<GastoDto?> ObtenerPorIdAsync(int id);
        Task<Resultado> CrearAsync(GastoDto dto);
        Task<Resultado> EditarAsync(GastoDto dto);
        Task<Resultado> EliminarAsync(int id);
        Task<ResumenDto> ObtenerResumenAsync();
    }
}
