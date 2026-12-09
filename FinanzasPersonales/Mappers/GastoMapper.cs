using FinanzasPersonales.DTOs;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Mappers
{
    // MAPPER de Gasto: Entidad <-> DTO
    public static class GastoMapper
    {
        // Entidad -> DTO
        public static GastoDto ADto(Gasto gasto)
        {
            return new GastoDto
            {
                Id = gasto.Id,
                Descripcion = gasto.Descripcion,
                Monto = gasto.Monto,
                Fecha = gasto.Fecha,
                CategoriaId = gasto.CategoriaId,
                CategoriaNombre = gasto.Categoria?.Nombre // si la categoría no se cargó, queda null
            };
        }

        // DTO -> Entidad (para crear uno nuevo)
        public static Gasto AEntidad(GastoDto dto)
        {
            return new Gasto
            {
                Descripcion = dto.Descripcion.Trim(),
                Monto = dto.Monto,
                Fecha = dto.Fecha.Date,
                CategoriaId = dto.CategoriaId
            };
        }

        // Copia los datos del DTO a una entidad que ya existe (para editar)
        public static void ActualizarEntidad(Gasto gasto, GastoDto dto)
        {
            gasto.Descripcion = dto.Descripcion.Trim();
            gasto.Monto = dto.Monto;
            gasto.Fecha = dto.Fecha.Date;
            gasto.CategoriaId = dto.CategoriaId;
        }
    }
}
