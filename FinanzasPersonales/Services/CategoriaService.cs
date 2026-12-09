using FinanzasPersonales.DTOs;
using FinanzasPersonales.Mappers;
using FinanzasPersonales.Repositories;

namespace FinanzasPersonales.Services
{
    // SERVICE: acá va la LÓGICA DE NEGOCIO (las reglas del sistema).
    // Usa el repositorio para leer/guardar, y el mapper para convertir entre Entidad y DTO.
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        // Recibimos la INTERFAZ, no la clase concreta (principio D de SOLID)
        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<List<CategoriaDto>> ObtenerTodasAsync()
        {
            var categorias = await _categoriaRepository.ObtenerTodasAsync();

            // Convertimos cada entidad a DTO con el mapper
            return categorias.Select(c => CategoriaMapper.ADto(c)).ToList();
        }

        public async Task<CategoriaDto?> ObtenerPorIdAsync(int id)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(id);

            if (categoria == null)
            {
                return null;
            }

            return CategoriaMapper.ADto(categoria);
        }

        public async Task<Resultado> CrearAsync(CategoriaDto dto)
        {
            // Regla de negocio: no se pueden repetir nombres
            if (await _categoriaRepository.ExisteNombreAsync(dto.Nombre.Trim()))
            {
                return Resultado.Error("Ya existe una categoría con ese nombre.");
            }

            var categoria = CategoriaMapper.AEntidad(dto);
            await _categoriaRepository.AgregarAsync(categoria);

            return Resultado.Ok("Categoría creada correctamente.");
        }

        public async Task<Resultado> EditarAsync(CategoriaDto dto)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.Id);

            if (categoria == null)
            {
                return Resultado.Error("La categoría no existe.");
            }

            if (await _categoriaRepository.ExisteNombreAsync(dto.Nombre.Trim(), dto.Id))
            {
                return Resultado.Error("Ya existe otra categoría con ese nombre.");
            }

            CategoriaMapper.ActualizarEntidad(categoria, dto);
            await _categoriaRepository.ActualizarAsync(categoria);

            return Resultado.Ok("Categoría modificada correctamente.");
        }

        public async Task<Resultado> EliminarAsync(int id)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(id);

            if (categoria == null)
            {
                return Resultado.Error("La categoría no existe.");
            }

            // Regla de negocio: no se puede borrar una categoría que tiene gastos
            if (categoria.Gastos.Any())
            {
                return Resultado.Error("No se puede eliminar la categoría porque tiene gastos asociados. Primero eliminá o mové esos gastos.");
            }

            await _categoriaRepository.EliminarAsync(categoria);

            return Resultado.Ok("Categoría eliminada correctamente.");
        }
    }
}
