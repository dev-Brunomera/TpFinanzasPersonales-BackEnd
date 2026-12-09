using FinanzasPersonales.DTOs;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Mappers
{
    // MAPPER: convierte Entidad -> DTO y DTO -> Entidad.
    // Lo hacemos "a mano" (sin librerías como AutoMapper) para que se entienda bien.
    public static class CategoriaMapper
    {
        // Entidad -> DTO (para mostrar en la vista)
        public static CategoriaDto ADto(Categoria categoria)
        {
            return new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                CantidadGastos = categoria.Gastos.Count,
                TotalGastado = categoria.Gastos.Sum(g => g.Monto)
            };
        }

        // DTO -> Entidad (para guardar en la base de datos)
        public static Categoria AEntidad(CategoriaDto dto)
        {
            return new Categoria
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim()
            };
        }

        // Copia los datos del DTO a una entidad que ya existe (para editar)
        public static void ActualizarEntidad(Categoria categoria, CategoriaDto dto)
        {
            categoria.Nombre = dto.Nombre.Trim();
            categoria.Descripcion = dto.Descripcion?.Trim();
        }
    }
}
