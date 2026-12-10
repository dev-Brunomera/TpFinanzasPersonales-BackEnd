using AutoMapper;
using FinanzasPersonales.DTOs;
using FinanzasPersonales.Models;

namespace FinanzasPersonales.Mappers
{
    
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<Gasto, GastoDto>()
                .ForMember(dto => dto.CategoriaNombre, opt => opt.MapFrom(gasto => gasto.Categoria!.Nombre));

            // DTO -> Entidad (para crear y editar)
            CreateMap<GastoDto, Gasto>()
                .ForMember(gasto => gasto.Id, opt => opt.Ignore())         // el Id lo maneja la base de datos
                .ForMember(gasto => gasto.Categoria, opt => opt.Ignore())  // alcanza con CategoriaId
                .ForMember(gasto => gasto.Descripcion, opt => opt.MapFrom(dto => dto.Descripcion.Trim()))
                .ForMember(gasto => gasto.Fecha, opt => opt.MapFrom(dto => dto.Fecha.Date)); // sin la hora

            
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
