using AutoMapper;
using FinanzasPersonales.DTOs;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Mappers
{
    // PERFIL DE AUTOMAPPER: acá le decimos qué clases puede convertir entre sí.
    // Las propiedades que se llaman IGUAL se copian solas.
    // Con ForMember configuramos sólo las que necesitan algo especial.
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ===== GASTO =====

            // Entidad -> DTO (para mostrar en la vista)
            // El nombre de la categoría está en otro objeto, por eso indicamos de dónde sacarlo
            CreateMap<Gasto, GastoDto>()
                .ForMember(dto => dto.CategoriaNombre, opt => opt.MapFrom(gasto => gasto.Categoria!.Nombre));

            // DTO -> Entidad (para crear y editar)
            CreateMap<GastoDto, Gasto>()
                .ForMember(gasto => gasto.Id, opt => opt.Ignore())         // el Id lo maneja la base de datos
                .ForMember(gasto => gasto.Categoria, opt => opt.Ignore())  // alcanza con CategoriaId
                .ForMember(gasto => gasto.Descripcion, opt => opt.MapFrom(dto => dto.Descripcion.Trim()))
                .ForMember(gasto => gasto.Fecha, opt => opt.MapFrom(dto => dto.Fecha.Date)); // sin la hora

            // ===== CATEGORIA =====

            // Entidad -> DTO (calculamos la cantidad de gastos y el total)
            CreateMap<Categoria, CategoriaDto>()
                .ForMember(dto => dto.CantidadGastos, opt => opt.MapFrom(categoria => categoria.Gastos.Count))
                .ForMember(dto => dto.TotalGastado, opt => opt.MapFrom(categoria => categoria.Gastos.Sum(g => g.Monto)));

            // DTO -> Entidad (para crear y editar)
            CreateMap<CategoriaDto, Categoria>()
                .ForMember(categoria => categoria.Id, opt => opt.Ignore())
                .ForMember(categoria => categoria.Gastos, opt => opt.Ignore())
                .ForMember(categoria => categoria.Nombre, opt => opt.MapFrom(dto => dto.Nombre.Trim()))
                .ForMember(categoria => categoria.Descripcion, opt => opt.MapFrom(dto => dto.Descripcion!.Trim()));
        }
    }
}
