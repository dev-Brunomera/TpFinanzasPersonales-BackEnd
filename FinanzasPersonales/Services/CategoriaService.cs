using AutoMapper;
using FinanzasPersonales.DTOs;
using FinanzasPersonales.Models;
using FinanzasPersonales.Repositories;

namespace FinanzasPersonales.Services
{
    
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMapper _mapper; //autoMapper

        
        public CategoriaService(ICategoriaRepository categoriaRepository, IMapper mapper)
        {
            _categoriaRepository = categoriaRepository;
            _mapper = mapper;
        }

        public async Task<List<CategoriaDto>> ObtenerTodasAsync()
        {
            var categorias = await _categoriaRepository.ObtenerTodasAsync();

           
            return _mapper.Map<List<CategoriaDto>>(categorias);
        }

        public async Task<CategoriaDto?> ObtenerPorIdAsync(int id)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(id);

            if (categoria == null)
            {
                return null;
            }

            return _mapper.Map<CategoriaDto>(categoria);
        }

        public async Task<Resultado> CrearAsync(CategoriaDto dto)
        {
            
            if (await _categoriaRepository.ExisteNombreAsync(dto.Nombre.Trim()))
            {
                return Resultado.Error("Ya existe una categoría con ese nombre.");
            }

            var categoria = _mapper.Map<Categoria>(dto);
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

            _mapper.Map(dto, categoria); 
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

            
            if (categoria.Gastos.Any())
            {
                return Resultado.Error("No se puede eliminar la categoría porque tiene gastos asociados. Primero eliminá o mové esos gastos.");
            }

            await _categoriaRepository.EliminarAsync(categoria);

            return Resultado.Ok("Categoría eliminada correctamente.");
        }
    }
}
