using AutoMapper;
using FinanzasPersonales.DTOs;
using FinanzasPersonales.Models;
using FinanzasPersonales.Repositories;

namespace FinanzasPersonales.Services
{
    // SERVICE de gastos: lógica de negocio de los gastos
    public class GastoService : IGastoService
    {
        private readonly IGastoRepository _gastoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMapper _mapper; // AutoMapper: convierte Entidad <-> DTO

        public GastoService(IGastoRepository gastoRepository, ICategoriaRepository categoriaRepository, IMapper mapper)
        {
            _gastoRepository = gastoRepository;
            _categoriaRepository = categoriaRepository;
            _mapper = mapper;
        }

        public async Task<List<GastoDto>> ObtenerTodosAsync(int? categoriaId = null)
        {
            var gastos = await _gastoRepository.ObtenerTodosAsync(categoriaId);
            return _mapper.Map<List<GastoDto>>(gastos);
        }

        public async Task<GastoDto?> ObtenerPorIdAsync(int id)
        {
            var gasto = await _gastoRepository.ObtenerPorIdAsync(id);

            if (gasto == null)
            {
                return null;
            }

            return _mapper.Map<GastoDto>(gasto);
        }

        public async Task<Resultado> CrearAsync(GastoDto dto)
        {
            var validacion = await ValidarAsync(dto);
            if (!validacion.Exito)
            {
                return validacion;
            }

            var gasto = _mapper.Map<Gasto>(dto);
            await _gastoRepository.AgregarAsync(gasto);

            return Resultado.Ok("Gasto registrado correctamente.");
        }

        public async Task<Resultado> EditarAsync(GastoDto dto)
        {
            var gasto = await _gastoRepository.ObtenerPorIdAsync(dto.Id);

            if (gasto == null)
            {
                return Resultado.Error("El gasto no existe.");
            }

            var validacion = await ValidarAsync(dto);
            if (!validacion.Exito)
            {
                return validacion;
            }

            _mapper.Map(dto, gasto); // copia los datos del DTO sobre la entidad que ya existe
            await _gastoRepository.ActualizarAsync(gasto);

            return Resultado.Ok("Gasto modificado correctamente.");
        }

        public async Task<Resultado> EliminarAsync(int id)
        {
            var gasto = await _gastoRepository.ObtenerPorIdAsync(id);

            if (gasto == null)
            {
                return Resultado.Error("El gasto no existe.");
            }

            await _gastoRepository.EliminarAsync(gasto);

            return Resultado.Ok("Gasto eliminado correctamente.");
        }

        // Arma los datos de la pantalla de inicio usando LINQ
        public async Task<ResumenDto> ObtenerResumenAsync()
        {
            var gastos = await _gastoRepository.ObtenerTodosAsync();
            var hoy = DateTime.Today;

            decimal totalGastado = gastos.Sum(g => g.Monto);

            var resumen = new ResumenDto
            {
                TotalGastado = totalGastado,
                CantidadGastos = gastos.Count,
                TotalMesActual = gastos
                    .Where(g => g.Fecha.Month == hoy.Month && g.Fecha.Year == hoy.Year)
                    .Sum(g => g.Monto),

                // Agrupamos los gastos por categoría y sumamos el monto de cada grupo
                TotalesPorCategoria = gastos
                    .GroupBy(g => g.Categoria!.Nombre)
                    .Select(grupo => new TotalPorCategoriaDto
                    {
                        Categoria = grupo.Key,
                        Total = grupo.Sum(g => g.Monto),
                        Porcentaje = totalGastado == 0 ? 0 : Math.Round(grupo.Sum(g => g.Monto) * 100 / totalGastado, 1)
                    })
                    .OrderByDescending(t => t.Total)
                    .ToList(),

                // Los 5 gastos más recientes (ya vienen ordenados por fecha desde el repositorio)
                UltimosGastos = _mapper.Map<List<GastoDto>>(gastos.Take(5))
            };

            return resumen;
        }

        // Reglas de negocio comunes para crear y editar (método privado para no repetir código)
        private async Task<Resultado> ValidarAsync(GastoDto dto)
        {
            if (!await _categoriaRepository.ExisteAsync(dto.CategoriaId))
            {
                return Resultado.Error("La categoría seleccionada no existe.");
            }

            if (dto.Monto <= 0)
            {
                return Resultado.Error("El monto debe ser mayor a 0.");
            }

            if (dto.Fecha.Date > DateTime.Today)
            {
                return Resultado.Error("No se puede registrar un gasto con fecha futura.");
            }

            return Resultado.Ok();
        }
    }
}
